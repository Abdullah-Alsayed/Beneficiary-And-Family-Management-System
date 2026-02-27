using BeneficiaryManagement.Application.Interfaces;
using BeneficiaryManagement.Application.Services;
using BeneficiaryManagement.Application.Validators;
using BeneficiaryManagement.Infrastructure.Data;
using BeneficiaryManagement.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── MVC ────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// ── Database ───────────────────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ── Application Services ───────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, BeneficiaryManagement.Infrastructure.UnitOfWork>();
builder.Services.AddScoped<IBeneficiaryRepository, BeneficiaryRepository>();
builder.Services.AddScoped<IBeneficiaryService, BeneficiaryService>();

// ── FluentValidation ───────────────────────────────────────────────────
builder.Services.AddValidatorsFromAssemblyContaining<CreateBeneficiaryValidator>(
     ServiceLifetime.Scoped
);
builder.Services.AddFluentValidationAutoValidation();

// ── Logging ─────────────────────────────────────────────────
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ── Middleware Pipeline ────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(name: "default", pattern: "{controller=Beneficiaries}/{action=Index}/{id?}");

app.Run();
