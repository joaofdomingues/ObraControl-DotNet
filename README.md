# ObraControl .NET — Portfolio demonstrator

Reimplementation plan of the original ObraControl workflow in C#/.NET for the Decimal opportunity. The original Python/SQLite project and this .NET implementation are separate codebases; this repository is a new implementation, not an automatic conversion.

## Architecture
- `ObraControl.Api`: ASP.NET Core 8 REST API, EF Core, MySQL, role-based authorization, invoice validation, audit events and project-cost dashboard.
- `ObraControl.WinForms`: Windows desktop client starter (C# WinForms).
- `ObraControl.Maui`: Android/Windows MAUI client starter. iOS builds require Apple tooling.
- `ObraControl.Tests`: unit tests for deterministic invoice validation rules.

Both clients call the same API. The API owns validation, authorization and persistence.

## Requirements
- .NET 8 SDK
- Visual Studio 2022 with **.NET desktop development** and **.NET Multi-platform App UI development** workloads for the Windows/MAUI clients. VS Code is suitable for editing and API work, but Visual Studio is the easier Windows UI build/debug environment.
- MySQL 8.x

## Run the API
1. Create a MySQL database/schema `obracontrol`.
2. Set environment variable `ConnectionStrings__Default` to your local connection string. Example (PowerShell):
   ```powershell
   $env:ConnectionStrings__Default = "server=localhost;port=3306;database=obracontrol;user=obracontrol_app;password=CHANGE_THIS"
   $env:Jwt__Key = "REPLACE_WITH_A_RANDOM_SECRET_AT_LEAST_32_CHARACTERS_LONG"
   ```
3. From `src/ObraControl.Api` run:
   ```powershell
   dotnet restore
   dotnet run
   ```
4. Open `/swagger` at the URL printed by ASP.NET Core.

For this portfolio starter, `EnsureCreated` creates a fresh schema on first run. For real deployments, replace it with EF Core migrations and proper secrets management. Do not expose this development API publicly.

## Demo data and users
The API seeds sample projects and three demo accounts on first run. Passwords are intentionally not hard-coded. Set `DemoUsers__Password` before first launch to a strong local-only password (minimum 12 characters). The accounts are `operator@obracontrol.local`, `reviewer@obracontrol.local`, and `director@obracontrol.local`, with Operator, Reviewer and Director roles respectively. Change/remove demo seeding before any public deployment.

## Main API routes
- `POST /api/auth/login`
- `GET /api/auth/me`
- `GET /api/dashboard`
- `GET/POST /api/invoices`
- `GET /api/invoices/{id}`
- `POST /api/invoices/{id}/decision` (Reviewer only)
- `GET /api/audit` (Reviewer/Director)
- `GET /api/projects`

## Current scope and honest status
This is a first .NET implementation scaffold. It has not been compiled or run in this environment (the .NET SDK is not installed here), so build and runtime validation must happen on your Windows 11 machine. The API includes the core data model, role checks, validation and audit workflow; the WinForms and MAUI projects are client starters and need further UI completion. Do not describe this as production-ready or claim the test suite passes until you run it.

## Suggested next steps
1. Compile API and fix any environment/compiler issues.
2. Exercise login, invoice submission, review and dashboard in Swagger.
3. Complete WinForms screens and connect them to the API.
4. Complete MAUI screens and test on Android emulator/device.
5. Add integration tests, migrations, PDF/OCR ingestion, structured logging and production security hardening.
