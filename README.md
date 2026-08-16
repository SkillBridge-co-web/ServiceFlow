# ServiceFlow

ServiceFlow is an ASP.NET Core 8 MVC service-management and inventory system for businesses that install and maintain gate automation, CCTV, video-phone, and related systems.

The application manages customers, products, inventory, technicians, service jobs, warranties, reports, notifications, and role-based dashboards.

---

## 1. Technologies Used

- ASP.NET Core 8 MVC
- SQL Server / SQL Server LocalDB
- Entity Framework Core
- ASP.NET Core Identity
- 4-Layer Architecture
- Repository Pattern
- Unit of Work
- Serilog
- REST API
- Swagger
- Background Service
- QuestPDF
- MailKit
- Bootstrap
- xUnit
- Moq
- FluentAssertions

---

## 2. Solution Structure

### ServiceFlow.Domain
Contains the core domain entities and enums.

### ServiceFlow.Business
Contains DTOs, service interfaces, business services, repository interfaces, mapping, business validation, and business exceptions.

### ServiceFlow.Data
Contains ApplicationDbContext, repositories, Unit of Work, ASP.NET Identity user, and Entity Framework Core migrations.

### ServiceFlow.Web
Contains MVC controllers, API controllers, Razor / Identity UI, ViewModels, Views, email services, background service, PDF generation, middleware, dashboards, and static files.

### ServiceFlow.Tests
Contains unit tests for important business rules.

---

# 3. Requirements Before Running

Please install:

- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB or SQL Server

---

# 4. How to Run ServiceFlow After Cloning

## Step 1 — Clone the Repository

Clone the repository and open:

`ServiceFlow.sln`

in Visual Studio 2022.

## Step 2 — Check the Database Connection

Open:

`ServiceFlow.Web/appsettings.json`

The project is configured by default to use SQL Server LocalDB. If the database environment is different, update only the `DefaultConnection` connection string.

The application automatically applies pending Entity Framework Core migrations when it starts.

## Step 3 — Restore Packages

Visual Studio normally restores NuGet packages automatically. If needed, run:

```powershell
dotnet restore
```

## Step 4 — Build

In Visual Studio:

`Build -> Build Solution`

The solution should build without errors.

## Step 5 — Configure the Email Credentials Supplied Privately

SMTP credentials are intentionally NOT stored in the repository.

The assessment email will include the demo sender email and Gmail App Password separately.

In Visual Studio:

1. Right-click `ServiceFlow.Web`.
2. Select `Manage User Secrets`.
3. A `secrets.json` file will open.
4. Paste the following structure:

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "DEMO_SENDER_EMAIL_SUPPLIED_PRIVATELY",
    "SenderPassword": "DEMO_APP_PASSWORD_SUPPLIED_PRIVATELY"
  }
}
```

5. Replace the two placeholder values with the credentials supplied privately with the repository submission.
6. Save the file.

These credentials are required to test ServiceFlow email functionality and are intentionally excluded from Git.

---

# 5. Demo Administrator Login

When no custom admin seed values are configured, ServiceFlow creates this local demonstration administrator automatically:

```text
Email: admin@serviceflow.local
Password: Admin123
```

Use this account to enter ServiceFlow as **Admin**.

Important:

- `admin@serviceflow.local` is a local demo login identifier.
- It is NOT a real mailbox.
- Do not use it to test receipt of email.
- Email tests should use a real email address that you can access.

---

# 6. Recommended Email Test Procedure

The simplest way to test the complete email flow is to create a temporary Technician account using an email address that you personally control.

## Test A — Create a Temporary Technician

1. Log in using the demo Admin account:

```text
Email: admin@serviceflow.local
Password: Admin123
```

2. Open:

`Users -> Create User`

3. Create a new temporary user with:

```text
Full Name: Test Technician
Email: YOUR_REAL_EMAIL_ADDRESS
Password: Test123
Confirm Password: Test123
Role: Technician
Specialization: Testing
Active Account: checked
```

Use an email address that you can access so that ServiceFlow notifications can be verified.

The temporary password must satisfy the project password rules: at least 6 characters, at least one uppercase letter, at least one lowercase letter, and at least one digit.

## Test B — Test New Job Assignment Email

1. While logged in as Admin, open `Service Jobs -> Create`.
2. Create a temporary service job and assign it to `Test Technician`.
3. Use any existing customer and any product with available stock.
4. Submit the job.
5. Check the inbox of the email address used for `Test Technician`.

The email should contain information such as job title, customer, scheduled date, priority, and assigned products.

## Test C — Test Schedule-Change Notification

1. Open the temporary Service Job.
2. Click `Edit`.
3. Change the Scheduled Date.
4. Save the changes.
5. Check the technician's inbox.

A rescheduling notification should be received.

## Test D — Test Technician Reassignment Notification

For this test, two Technician accounts may be used.

1. Create or select another Technician.
2. Edit the temporary Service Job.
3. Change the assigned Technician.
4. Save.

ServiceFlow can notify both the previous technician and the newly assigned technician.

## Test E — Test Cancellation Notification

1. Open the temporary Service Job.
2. Update its status to `Cancelled` using an account permitted to update job status.
3. Check the assigned technician's inbox.

A cancellation notification should be received.

---

# 7. Password Reset Email Test

A real email address must be used for this test. The local demo address `admin@serviceflow.local` cannot receive email.

Use the temporary Technician created earlier.

1. Log out of ServiceFlow.
2. Open the Login page.
3. Click `Forgot your password?`
4. Enter the temporary Technician's real email address.
5. Submit the form.
6. Open the received reset-password email.
7. Open the reset link on the SAME PC on which ServiceFlow is running.

Important development note: the reset link uses a local development URL such as `https://localhost:PORT/...`. `localhost` refers to the machine running ServiceFlow, so during local testing the reset link should be opened on the same computer running the application.

8. Enter a new valid password.
9. Submit the reset.
10. Return to Login.
11. Sign in using the Technician email and the NEW password.

The previous password should no longer be accepted after a successful reset.

---

# 8. Clean Up After Email Testing

After the email test is completed, the temporary records can be removed.

Recommended order:

1. Delete or cancel the temporary test Service Job as appropriate.
2. Return to `Users`.
3. Find `Test Technician`.
4. Delete the temporary account.

This keeps the demonstration database clean after testing.

If the user cannot be deleted because it is referenced by data, remove or clean up the related test data first.

---

# 9. Main Roles

## Admin
Admin can manage customers, categories, products, users, service jobs, reports, PDF export, Swagger/API, inventory, and warranties.

## Sales
Sales can manage customers, view categories and products, create/edit service jobs, and view/export reports. Sales does not manage users or update Service Job status.

## Technician
Technicians can access their dashboard, view assigned jobs, view job details, and update permitted job statuses for their assigned jobs.

---

# 10. Service Job Features

Service Jobs support customer selection, technician assignment, scheduled date, priority, warranty expiration date, multiple products, product quantities, net job price, status tracking, technician notes, and status history.

Inventory is deducted automatically when products are assigned, and stock is restored where required when jobs are cancelled or deleted.

---

# 11. Product Categories and Demonstration Data

Example categories include:

- Sliding Gate Automation
- Swing Gate Automation
- Security & Video Systems
- Installation Tools & Accessories

Example products include:

- Elixo 500
- Elixo 800
- Benincà BOB
- Benincà BILL
- UNV Camera 2MP
- UNV Camera 5MP
- Video Door Phone Kit
- Technician Tool Kit
- Gate & CCTV Accessories Kit

---

# 12. Validation

ServiceFlow implements client-side validation, server-side validation, and Business-layer validation.

Examples include valid quantities, sufficient stock, future scheduled dates, valid warranty dates, duplicate-product prevention, unique category names, unique product serial numbers, valid customer relationships, and valid technician assignments.

---

# 13. Query Optimization

The project uses `AsNoTracking()`, database-side filtering, database-side sorting, database-side pagination using `Skip()` and `Take()`, `CountAsync()`, `AnyAsync()` / existence queries, and `Include()` / `ThenInclude()` where related data is required.

---

# 14. Background Service

ServiceFlow contains an ASP.NET Core Background Service that periodically checks overdue Service Jobs, expired warranties, and warranties expiring within 30 days.

---

# 15. Logging

Serilog is used for application logging, including startup, application errors, email delivery errors, and background-service activity. Generated log files are excluded from Git.

---

# 16. REST API and Swagger

ServiceFlow exposes REST endpoints for Customers, Categories, Products, and Service Jobs.

When running in Development mode, Swagger is available at:

`/swagger`

The exact localhost port may differ on another computer.

---

# 17. Reports and PDF Export

Admin and Sales users can generate Service Job Reports filtered by date range, status, priority, technician, customer, and category. Reports can be exported to PDF using QuestPDF.

---

# 18. Unit Tests

Tests are located in `ServiceFlow.Tests` and cover customer operations, service-job creation, inventory deduction, insufficient-stock handling, transaction rollback, stock restoration, completion behavior, and overdue-job behavior.

Run from:

`Test -> Test Explorer -> Run All Tests`

---

# 19. Security Notes

ServiceFlow uses ASP.NET Core Identity, password hashing, role-based authorization, login/logout, account lockout, password reset, inactive-account restrictions, anti-forgery validation, and User Secrets for sensitive credentials.

No SMTP password is stored in the Git repository.

The demo Administrator password is only for the local academic demonstration account created in a fresh local database.

---

# 20. Quick Assessment Checklist

After cloning, the fastest full test is:

1. Open `ServiceFlow.sln`.
2. Update the connection string only if necessary.
3. Configure the supplied SMTP credentials using `Manage User Secrets`.
4. Build the solution.
5. Run `ServiceFlow.Web`.
6. Login with `admin@serviceflow.local` / `Admin123`.
7. Browse the Admin Dashboard.
8. Test Customers / Categories / Products.
9. Create a temporary Technician using an accessible real email address.
10. Create a Service Job assigned to that Technician.
11. Confirm the assignment email is received.
12. Test Forgot Password with the temporary Technician email.
13. Test Reports and PDF export.
14. Open `/swagger` and test the REST API.
15. Run all Unit Tests.
16. Delete temporary test records when finished.

---

## Academic Project

ServiceFlow was developed as an academic ASP.NET Core 8 MVC project.
