# Contributing

Clone the repository and open its directory in PowerShell.

```powershell
git clone https://github.com/rah-salah/Hotel-Room-Reservation-System.git
Set-Location Hotel-Room-Reservation-System
git switch -c feature/room-management
```

Choose a descriptive `feature/` branch name for your assigned work. Build and test the backend before committing changes.

```powershell
dotnet build backend/HRRS.sln
dotnet test backend/HRRS.sln
git add <files-you-changed>
git commit -m "Describe the completed change"
git push -u origin feature/room-management
```

Replace the example branch name and file list with your own. Open a pull request on GitHub targeting `main`. Ask a teammate to review the changes, address feedback and merge after approval. Coordinate with teammates before changing shared contracts.
