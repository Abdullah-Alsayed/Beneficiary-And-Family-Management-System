(function () {
    'use strict';
    
    // --- API Service (Handles Server Communication) ---
    const BeneficiaryAPI = {
        async getDetails(id) {
            const res = await fetch(`/Beneficiaries/Details/${id}`);
            return await res.json();
        },
        async create(formData) {
            const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
            return await fetch('/Beneficiaries/Create', {
                method: 'POST',
                headers: { 'RequestVerificationToken': token },
                body: formData
            }).then(r => r.json());
        },
        async update(formData) {
            const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
            return await fetch('/Beneficiaries/Edit', {
                method: 'POST',
                headers: { 'RequestVerificationToken': token },
                body: formData
            }).then(r => r.json());
        },
        async remove(id) {
            const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
            const fd = new FormData();
            fd.append('id', id);
            return await fetch('/Beneficiaries/Delete', {
                method: 'POST',
                headers: { 'RequestVerificationToken': token },
                body: fd
            }).then(r => r.json());
        }
    };

    // --- UI Service (Handles Rendering & Form Manipulation) ---
    const UIService = {
        createModal: null,
        detailsModal: null,
        editModal: null,
        dataTable: null,

        initModals() {
            this.createModal = new bootstrap.Modal(document.getElementById('createModal'));
            this.detailsModal = new bootstrap.Modal(document.getElementById('detailsModal'));
            this.editModal = new bootstrap.Modal(document.getElementById('editModal'));
        },

        initDataTable() {
            this.dataTable = new DataTable('#beneficiaryTable', {
                serverSide: true,
                processing: true,
                searching: false,
                lengthChange: false,
                ordering: false,
                ajax: function (data, callback, settings) {
                    $.ajax({
                        url: '/Beneficiaries/List',
                        type: 'GET',
                        data: {
                            PageNumber: Math.floor(data.start / data.length) + 1,
                            PageSize: data.length
                        },
                        success: function (res) {
                            callback({
                                draw: data.draw,
                                recordsTotal: res?.totalCount || 0,
                                recordsFiltered: res?.totalCount || 0,
                                data: res?.data || []
                            });
                        },
                        error: function (err) {
                            console.error("DataTables Error:", err);
                            callback({
                                draw: data.draw,
                                recordsTotal: 0,
                                recordsFiltered: 0,
                                data: []
                            });
                        }
                    });
                },
                columns: [
                    { data: 'name', render: data => `<strong>${Utils.esc(data)}</strong>` },
                    { data: 'nationalId', render: data => `<small class="text-monospace">${Utils.esc(data)}</small>` },
                    { data: 'dateOfBirth', render: data => Utils.formatDate(data) },
                    {
                        data: 'familyMembers',
                        render: data => `<span class="badge bg-info text-dark">${data ? data.length : 0} Members</span>`,
                        className: 'text-center'
                    },
                    { data: 'createdAt', render: data => `<small class="text-muted">${Utils.formatDateTime(data)}</small>` },
                    {
                        data: null,
                        orderable: false,
                        className: 'text-center',
                        render: (data, type, row) => `
                            <div class="btn-group btn-group-sm">
                                <button class="btn btn-outline-primary view-details-btn" data-id="${row.id}" title="View Details">
                                    View
                                </button>
                                <button class="btn btn-outline-secondary edit-btn" data-id="${row.id}" title="Edit Beneficiary">
                                    Edit
                                </button>
                                <button class="btn btn-outline-danger delete-btn" data-id="${row.id}" title="Delete Beneficiary">
                                    Delete
                                </button>
                            </div>`
                    }
                ],
                order: [],
                pageLength: 10
            });
        },

        showLoading(container) {
            container.innerHTML = '<div class="text-center py-4"><div class="spinner-border text-primary" role="status"></div></div>';
        },

        modalDetails(data) {
            const body = document.getElementById('detailsModalBody');
            body.innerHTML = `
                <div class="mb-3 border-bottom pb-2">
                    <h1 class="h5 text-primary mb-1">${Utils.esc(data.name)}</h1>
                    <p class="text-muted small mb-0">ID: ${Utils.esc(data.nationalId)} | DOB: ${Utils.formatDate(data.dateOfBirth)}</p>
                </div>
                <h6 class="fw-bold mb-3">Family Members (${data.familyMembers.length})</h6>
                <div class="list-group list-group-flush">
                    ${data.familyMembers.map(m => `
                        <div class="list-group-item d-flex justify-content-between align-items-center bg-light rounded mb-2 border-0">
                            <div>
                                <span class="fw-bold d-block">${Utils.esc(m.name)}</span>
                                <small class="text-primary">${Utils.esc(m.relation)}</small>
                            </div>
                            <span class="badge bg-white text-dark shadow-sm px-3">${m.age} Years</span>
                        </div>
                    `).join('')}
                </div>`;
        },

        modalEditForm(data) {
            document.getElementById('edit-Id').value = data.id;
            document.getElementById('edit-Name').value = data.name;
            document.getElementById('edit-NationalId').value = data.nationalId;
            document.getElementById('edit-DateOfBirth').value = data.dateOfBirth.split('T')[0];

            const container = document.getElementById('editFamilyMembersContainer');
            container.innerHTML = '';
            data.familyMembers.forEach((m, i) => {
                const row = this.buildFamilyRow(i);
                container.appendChild(row);
                row.querySelector(`[name="FamilyMembers[${i}].Name"]`).value = m.name;
                row.querySelector(`[name="FamilyMembers[${i}].Relation"]`).value = m.relation;
                row.querySelector(`[name="FamilyMembers[${i}].Age"]`).value = m.age;
                
                // Add hidden ID for existing members
                const idInput = document.createElement('input');
                idInput.type = 'hidden';
                idInput.name = `FamilyMembers[${i}].Id`;
                idInput.value = m.id;
                row.appendChild(idInput);
            });

            // Re-parse validation for the edit form
            const form = document.querySelector('#editModalBody form');
            $(form).removeData("validator").removeData("unobtrusiveValidation");
            $.validator.unobtrusive.parse(form);
        },

        buildFamilyRow(i) {
            const div = document.createElement('div');
            div.className = 'border rounded p-3 mb-3 bg-light position-relative';
            div.innerHTML = `
                <button type="button" class="btn-close position-absolute top-0 end-0 m-2 remove-member-btn" aria-label="Remove"></button>
                <h6>Member #<span class="m-idx">${i + 1}</span></h6>
                <div class="row g-2">
                    <div class="col-md-6">
                        <label class="small fw-bold">Name</label>
                        <input name="FamilyMembers[${i}].Name" class="form-control form-control-sm" required maxlength="150" />
                        <span class="text-danger small" data-valmsg-for="FamilyMembers[${i}].Name"></span>
                    </div>
                    <div class="col-md-3">
                        <label class="small fw-bold">Relation</label>
                        <select name="FamilyMembers[${i}].Relation" class="form-select form-select-sm" required>
                            <option value="">--</option>
                            ${RELATIONS.map(r => `<option value="${r}">${r}</option>`).join('')}
                        </select>
                        <span class="text-danger small" data-valmsg-for="FamilyMembers[${i}].Relation"></span>
                    </div>
                    <div class="col-md-3">
                        <label class="small fw-bold">Age</label>
                        <input name="FamilyMembers[${i}].Age" type="number" class="form-control form-control-sm" min="0" max="120" required />
                        <span class="text-danger small" data-valmsg-for="FamilyMembers[${i}].Age"></span>
                    </div>
                </div>`;
            return div;
        },

        reIndexFamily(container) {
            container.querySelectorAll('.border').forEach((row, i) => {
                row.querySelector('.m-idx').textContent = i + 1;
                
                row.querySelectorAll('[name]').forEach(el => {
                    el.name = el.name.replace(/FamilyMembers\[\d+\]/, `FamilyMembers[${i}]`);
                });

                row.querySelectorAll('[data-valmsg-for]').forEach(el => {
                    el.setAttribute('data-valmsg-for', el.getAttribute('data-valmsg-for').replace(/FamilyMembers\[\d+\]/, `FamilyMembers[${i}]`));
                });
            });

            // Re-parse validation since elements were modified/added
            const form = container.closest('form');
            if (form) {
                $(form).removeData("validator").removeData("unobtrusiveValidation");
                $.validator.unobtrusive.parse(form);
            }
        }
    };

    // --- Action Handlers (Bridge between Events and Services) ---
    const ActionHandlers = {
        async handleViewDetails(id) {
            UIService.showLoading(document.getElementById('detailsModalBody'));
            UIService.detailsModal.show();
            const result = await BeneficiaryAPI.getDetails(id);
            UIService.modalDetails(result.data);
        },

        async handleEdit(id) {
            UIService.editModal.show();
            const result = await BeneficiaryAPI.getDetails(id);
            UIService.modalEditForm(result.data);
        },  

        async handleSubmitCreate() {
            const form = document.querySelector('#createModalBody form');
            
            // Client-side validation check
            if (!$(form).valid()) return;

            // Duplicate family member name check
            const names = Array.from(form.querySelectorAll('[name$=".Name"]')).map(i => i.value.trim().toLowerCase()).filter(v => v);
            if (new Set(names).size !== names.length) {
                Utils.showToast('Family members cannot have duplicate names.', 'error');
                return;
            }

            const btn = document.getElementById('submitCreateBtn');
            Utils.toggleBtnLoading(btn, true, 'Saving...');

            try {
                const json = await BeneficiaryAPI.create(new FormData(form));
                if (json.isSuccess) {
                    UIService.createModal.hide();
                    UIService.dataTable.ajax.reload();
                    Utils.showToast(json.message || 'Beneficiary created!', 'success');
                } else {
                    Utils.showToast(json.message || 'Validation failed.', 'error');
                }
            } finally {
                Utils.toggleBtnLoading(btn, false, 'Save Beneficiary');
            }
        },

        async handleSubmitEdit() {
            const form = document.querySelector('#editModalBody form');

            // Client-side validation check
            if (!$(form).valid()) return;
            
            // Duplicate family member name check
            const names = Array.from(form.querySelectorAll('[name$=".Name"]')).map(i => i.value.trim().toLowerCase()).filter(v => v);
            if (new Set(names).size !== names.length) {
                Utils.showToast('Family members cannot have duplicate names.', 'error');
                return;
            }

            const btn = document.getElementById('submitEditBtn');
            Utils.toggleBtnLoading(btn, true, 'Updating...');

            try {
                const json = await BeneficiaryAPI.update(new FormData(form));
                if (json.isSuccess) {
                    UIService.editModal.hide();
                    UIService.dataTable.ajax.reload();
                    Utils.showToast(json.message || 'Beneficiary updated!', 'success');
                } else {
                    Utils.showToast(json.message || 'Failed to update.', 'error');
                }
            } finally {
                Utils.toggleBtnLoading(btn, false, 'Update Changes');
            }
        },

        async handleDelete(id) {
            const res = await Swal.fire({
                title: 'Are you sure?',
                text: 'Delete this beneficiary and all family members?',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                confirmButtonText: 'Yes, delete!'
            });

            if (res.isConfirmed) {
                const json = await BeneficiaryAPI.remove(id);
                if (json.isSuccess) {
                    UIService.dataTable.ajax.reload();
                    Utils.showToast(json.message || 'Record removed.', 'success');
                } else {
                    Utils.showToast(json.message || 'Failed to delete.', 'error');
                }
            }
        }
    };

    // --- Utilities ---
    const Utils = {
        esc(s) { return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); },
        formatDate(iso) { return iso ? new Date(iso).toLocaleDateString() : '—'; },
        formatDateTime(iso) { return iso ? new Date(iso).toLocaleString() : '—'; },
        toggleBtnLoading(btn, isLoading, text) {
            btn.disabled = isLoading;
            btn.innerHTML = isLoading ? `<span class="spinner-border spinner-border-sm"></span> ${text}` : text;
        },
        showToast(message, icon = 'success') {
            const Toast = Swal.mixin({
                toast: true,
                position: 'top-end',
                showConfirmButton: false,
                timer: 3000,
                timerProgressBar: true,
                didOpen: (toast) => {
                    toast.addEventListener('mouseenter', Swal.stopTimer)
                    toast.addEventListener('mouseleave', Swal.resumeTimer)
                }
            });
            Toast.fire({
                icon: icon,
                title: message
            });
        }
    };

    // --- Initialization ---
    document.addEventListener('DOMContentLoaded', () => {
        if (!document.getElementById('beneficiaryTable')) return;

        UIService.initModals();
        UIService.initDataTable();

        // Global Action Delegation for Table
        document.getElementById('beneficiaryTable').addEventListener('click', e => {
            const btn = e.target.closest('button');
            if (!btn) return;
            const id = btn.dataset.id;
            if (btn.classList.contains('view-details-btn')) ActionHandlers.handleViewDetails(id);
            if (btn.classList.contains('edit-btn')) ActionHandlers.handleEdit(id);
            if (btn.classList.contains('delete-btn')) ActionHandlers.handleDelete(id);
        });

        // Create Modal Reset & Initial Row
        document.getElementById('openCreateBtn').addEventListener('click', () => {
            const form = document.querySelector('#createModalBody form');
            form.reset();
            
            // Clear validation errors
            $(form).find('.field-validation-error').empty();
            $(form).find('.input-validation-error').removeClass('input-validation-error');
            $(form).removeData("validator").removeData("unobtrusiveValidation");
            
            const container = document.getElementById('familyMembersContainer');
            container.innerHTML = '';
            container.appendChild(UIService.buildFamilyRow(0));
            
            // Parse validation
            $.validator.unobtrusive.parse(form);
            
            UIService.createModal.show();
        });

        // Add Member Button Listeners
        document.addEventListener('click', e => {
            if (e.target.id === 'addMemberBtn' || e.target.id === 'editAddMemberBtn') {
                const isEdit = e.target.id === 'editAddMemberBtn';
                const container = document.getElementById(isEdit ? 'editFamilyMembersContainer' : 'familyMembersContainer');
                container.appendChild(UIService.buildFamilyRow(container.querySelectorAll('.border').length));
                UIService.reIndexFamily(container);
            }
            if (e.target.classList.contains('remove-member-btn')) {
                const container = e.target.closest('[id*="FamilyMembersContainer"]') || e.target.closest('#familyMembersContainer');
                if (container.querySelectorAll('.border').length > 1) {
                    e.target.closest('.border').remove();
                    UIService.reIndexFamily(container);
                } else {
                    Utils.showToast('At least one family member is required.', 'warning');
                }
            }
        });

        // Submit Buttons
        document.getElementById('submitCreateBtn').addEventListener('click', ActionHandlers.handleSubmitCreate);
        document.getElementById('submitEditBtn').addEventListener('click', ActionHandlers.handleSubmitEdit);
    });

})();
