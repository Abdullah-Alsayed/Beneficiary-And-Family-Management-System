# Beneficiary & Family Management System

This is a small web application I built for the EFB technical assignment. It allows registering a Beneficiary and adding their Family Members.

## Tech Used

- ASP.NET Core MVC
- Entity Framework Core (SQL Server)
- Clean Architecture (divided into Domain, Application, Infrastructure, Web)
- FluentValidation (for server-side validation)
- Unit of Work pattern (to make sure saving a Beneficiary and their Family Members happens in a single transaction)
- Bootstrap & jQuery (for the UI and AJAX requests)

## Project Structure

I separated the project into 4 main layers to keep things clean:

- **Domain:** Has the basic classes (`Beneficiary` and `FamilyMember`).
- **Application:** Contains the business logic, services, DTOs, and validations.
- **Infrastructure:** Handles the database stuff (`DbContext`, Repositories, and Unit of Work).
- **Web:** The main ASP.NET Core MVC project with controllers, views, and JavaScript.

## How to run the project

1. Open the solution in Visual Studio.
2. Go to the `BeneficiaryManagement.Web` project and update the connection string in `appsettings.json` to match your local SQL Server.
3. Open the **Package Manager Console**, select `BeneficiaryManagement.Infrastructure` as the Default project, and run:
   `Update-Database`
4. Run the project (F5).

Let me know if you have any issues running it!
