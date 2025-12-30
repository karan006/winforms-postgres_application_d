# Final_Project

Lightweight Windows Forms application for managing employee records using PostgreSQL (`Npgsql`).  
Targets .NET 10 and C# 14.0. Designed for Visual Studio 2026.

## Features
- Create, read, update, delete employees (`id`, `ename`, `age`, `designation`, `salary`).
- Search employees by name.
- Data grid display with double-click to edit.
- Included report form (`ReportForm`) with CSV export and print preview.

## Requirements
- .NET 10 SDK
- Visual Studio 2026 (or another IDE that supports .NET 10)
- PostgreSQL server
- NuGet packages:
  - `Npgsql`

## Database schema
Example `employee` table used by the app:



## Configuration
- Connection string is stored as a private readonly field in `Form1`:



Recommended pattern: replace hard-coded string with a config retrieval (e.g., `Environment.GetEnvironmentVariable` or `IConfiguration`).

## How to run
1. Ensure PostgreSQL is running and the `employee` table exists.
2. Update the connection string in `Final Project\Form1.cs` (or switch to a secure config).
3. Open the solution in Visual Studio 2026.
4. Restore NuGet packages.
5. Build and run the project.

## Using the app
- Use the form to insert, update, delete, and view employees.
- Use the search box to filter by `ename`. The search is incremental and bound to `TextChanged`.

Report:
- Open the `ReportForm` (file `ReportForm.cs`) to load all employees, export CSV, or preview print.

## Known issues and root-cause analysis
- Symptom: `System.InvalidOperationException: Can't close, connection is in state Connecting`.
- Root cause: `OpenAsync()` was invoked without awaiting in synchronous event handlers, causing the connection to be disposed/closed while still connecting. Multiple rapid `TextChanged` events can create concurrent connection attempts.
- Related bug: SQL string uses T-SQL style concatenation (`@ename +'%'`) — PostgreSQL uses parameterized values or `||` operator; simpler: set the parameter value to include `%` and use `LIKE @ename`.
- Concrete fixes:
- Await `conn.OpenAsync()` (make handlers `async`) or use synchronous `conn.Open()` consistently.
- Correct SQL to `LIKE @ename` and pass `searchValue + "%"`.
- Debounce `TextChanged` events to reduce DB traffic.

## Recommended improvements
- Move connection string into configuration (environment/user secrets).
- Use a single data-access layer or repository to centralize connection/command handling.
- Use async/await consistently; avoid `async void` except for event handlers.
- Add input validation and exception handling around all DB calls.
- Add tests for data-access logic.

## Contributing
- Follow repository conventions in `.editorconfig` and `CONTRIBUTING.md` (create them if missing).
- Keep commits focused and include a clear description of any DB/schema changes.

## Troubleshooting
- "No records found." — verify table contents and connection string.
- "ID must be a valid integer." — ensure the `ID` field contains numeric values.
- If you see the `Connecting` exception, apply the async fixes described above.

## License
Add a license file (`LICENSE`) appropriate for your project.
