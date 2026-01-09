# Library WinForms (.NET 8) + SQL Server Template

## 1) Prerequisites
- Visual Studio 2022 (recommended) with ".NET desktop development" workload
- SQL Server (default instance on localhost) + SSMS

## 2) Create Database
Open SSMS and run `Database.sql`.

## 3) Connection string
Open `Library.WinForms/App.config` and ensure:

Server=localhost;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;

If you use a named instance, use:
Server=localhost\YOUR_INSTANCE;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;

## 4) Restore + Run
Open `Library.sln` in Visual Studio, Restore NuGet packages, then Run `Library.WinForms`.

## Included features
- Books: CRUD + search
- Readers: CRUD + search
- Loans: Create loan (check stock + reader status) + return (restore stock + fine if overdue)
- Overdue report: list overdue borrowing loans
