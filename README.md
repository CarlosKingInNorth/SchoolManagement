<div align="center">

# School Management

**A school administration app covering enrolment, attendance, timetables, marks and fees.**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-Interactive_Server-512BD4?logo=blazor&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-Dapper_+_stored_procedures-CC2927)
![Status](https://img.shields.io/badge/status-learning_project-orange)

[Screenshots](#screenshots) · [Features](#features) · [Architecture](#architecture) · [Getting started](#getting-started) · [Database](#database) · [Limitations](#known-limitations)

</div>

A Blazor front end talks to an ASP.NET Core API, which reads and writes SQL Server through Dapper. I built it to practise structuring a complete C# application, from the database call to the screen.

![Weekly timetable with coloured lessons, breaks and rooms](docs/images/timetable.png)

## Screenshots

| Students | Attendance |
|---|---|
| ![Student list with class, section and status](docs/images/students.png) | ![Attendance roll call and history](docs/images/attendance.png) |

| Invoices | Sign in |
|---|---|
| ![Invoices with status and balance](docs/images/invoices.png) | ![Sign-in page](docs/images/login.png) |

<sub>All people and figures shown are fictional.</sub>

## Features

| Area | What it does |
|---|---|
| **School setup** | Academic years, terms, classes, sections, subjects, rooms and the school profile |
| **Students** | Student records by class and section, with linked guardians |
| **Staff** | Staff records, roles and user accounts |
| **Attendance** | Daily roll call for students and staff, clock-in and clock-out for staff, and a history that can be corrected |
| **Timetable** | Weekly grid per class; click an empty slot to add a lesson, or print one class or all of them |
| **Exams and marks** | Exams, assessments per subject and class, and mark entry for a whole class with a maximum-mark check |
| **Fees** | Fee structures, invoices with charges and discounts, and payments against open invoices |
| **Announcements** | School notices, with a counter in the top bar |

## Architecture

```mermaid
flowchart LR
    B["Browser"] <-->|"SignalR"| W["SchoolManagement<br/>Blazor Server UI"]
    W -->|"HTTP + JSON"| A["SchoolManagementApi<br/>ASP.NET Core"]
    A -->|"Dapper"| D[("SQL Server")]
    L["SchoolManagementLib<br/>models and interfaces"] -.-> W
    L -.-> A
```

| Project | Responsibility |
|---|---|
| [`SchoolManagementLib`](SchoolManagementLib) | Models and service interfaces shared by both sides |
| [`SchoolManagementApi`](SchoolManagementApi) | REST controllers and Dapper data access |
| [`SchoolManagement`](SchoolManagement) | Blazor pages, layout and the HTTP clients that call the API |

**One interface, two implementations.** `IStudents`, for example, is implemented in the API by [`StudentsImpl`](SchoolManagementApi/Implem/Student/StudentsImpl.cs), which queries SQL Server, and in the UI by [`StudentsService`](SchoolManagement/Services/Student/StudentsService.cs), which calls the API. Pages depend only on the interface, and every module follows the same pattern.

**Code worth a look**

- [`TimetableBase.cs`](SchoolManagement/Components/Pages/Timetables/TimetableBase.cs) builds the timetable grid from a fixed school day (periods, break, lunch) and snaps irregular entries into the nearest earlier slot.
- [`DapperExtensions.cs`](SchoolManagementApi/Implem/DapperExtensions.cs) maps SQL `time` columns to `TimeOnly` properties.

## Getting started

### You need

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or LocalDB, and the `sqlcmd` tool

### 1. Clone and configure

```powershell
git clone https://github.com/CarlosKingInNorth/SchoolManagement.git
cd SchoolManagement
Copy-Item SchoolManagementApi/appsettings.example.json SchoolManagementApi/appsettings.json
Copy-Item SchoolManagement/appsettings.example.json SchoolManagement/appsettings.json
```

Set `ApiConnection` in `SchoolManagementApi/appsettings.json` to your SQL Server. Git ignores both `appsettings.json` files, so your connection string stays on your machine.

### 2. Create the database

```powershell
$server = "localhost"   # or "(localdb)\MSSQLLocalDB"
sqlcmd -S $server -E -C -I -f 65001 -i database/01_schema.sql
sqlcmd -S $server -E -C -I -f 65001 -i database/02_procedures.sql
sqlcmd -S $server -E -C -I -f 65001 -i database/03_sample_data.sql
```

This creates `SCHOOLMANAGEMENTDB` with fictional sample data. If the database already exists, stop after the first script reports it: the second one would replace its procedures.

### 3. Run

Use two terminals:

```powershell
dotnet run --project SchoolManagementApi
```

```powershell
dotnet run --project SchoolManagement
```

Open **http://localhost:5091** and sign in as `admin` with the password `Demo123!`. The API listens on `http://localhost:5014`; that address is set in [`SchoolManagement/Program.cs`](SchoolManagement/Program.cs).

## Database

The scripts are in [`database`](database).

Simple lists are read directly from tables. Everything else goes through stored procedures.

<details>
<summary><b>Tables and stored procedures the API calls</b></summary>

**Tables read directly:** `AcademicYears`, `Announcements`, `Assessments`, `Classes`, `Exams`, `FeeStructures`, `Guardians`, `Roles`, `Rooms`, `Sections`, `Staff`, `Students`, `Subjects`, `Terms`, `Timetable`, `Users`

**Sign-in:** `Ps_Login`

**Reads:** `Ps_GetFeeDiscounts`, `Ps_GetFeePayments`, `Ps_GetInvoiceLines`, `Ps_GetMarks`, `Ps_GetSchoolProfile`, `Ps_GetStaffAttendance`, `Ps_GetStudentAttendance`, `Ps_GetStudentGuardians`, `Ps_GetStudentInvoices`

**Writes:** `Ps_AcademicYears`, `Ps_Announcements`, `Ps_Assessments`, `Ps_Classes`, `Ps_Exams`, `Ps_FeeDiscounts`, `Ps_FeePayments`, `Ps_FeeStructures`, `Ps_Guardians`, `Ps_InvoiceLines`, `Ps_Marks`, `Ps_Roles`, `Ps_Rooms`, `Ps_SchoolProfile`, `Ps_Sections`, `Ps_Staff`, `Ps_StaffAttendance`, `Ps_StudentAttendance`, `Ps_StudentGuardians`, `Ps_StudentInvoices`, `Ps_Students`, `Ps_Subjects`, `Ps_Terms`, `Ps_Timetable`, `Ps_Users`

Each write procedure takes a `@TpMaj` action code (`1` add, `2` edit, `3` delete) and returns a `Result` message for the user.

</details>

## Known limitations

This is a learning project and is not ready for real student data:

- The API does not check who is calling. The sign-in page starts a session, but endpoints and pages are not protected.
- Passwords are not stored safely. Sign-in compares the typed password with the stored value as plain text, while the Users page saves an SHA-256 hash, so accounts created there cannot sign in yet.
- The dashboard is a placeholder, and the Reports menu item has no page yet.
- There are no automated tests.

## Next steps

- [x] Add the database scripts, sample data and screenshots
- [ ] Protect the API and pages, with permissions by role
- [ ] Hash passwords properly, for example with `PasswordHasher<T>`, and check them at sign-in
- [ ] Build the dashboard and reports
- [ ] Add tests

## Related project

[EduFlow](https://github.com/CarlosKingInNorth/EduFlow) is my multi-school platform, with tenant isolation, token-based sign-in and integration tests.
