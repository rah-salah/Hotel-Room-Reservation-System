# Hotel-Room-Reservation-System
Hotel Room Reservation and Management System built with React, ASP.NET Core Web API and SQL Server.

## Backend foundation

Install the .NET 10 SDK, then run these commands from the repository root.

```powershell
dotnet build backend/HRRS.sln
dotnet test backend/HRRS.sln
dotnet run --project backend/HRRS.API
```

Open the `/swagger` path on the address printed by the API. The foundation currently exposes the API documentation only. Hotel workflows and database integration are planned for later checkpoints.

The solution contains the API host, Core project, Infrastructure project and automated tests. Core holds shared application types. Infrastructure will contain database access and application services. The API hosts controllers and HTTP configuration.
