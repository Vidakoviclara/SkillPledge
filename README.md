# SkillPledge

## Run locally

On Windows, use the template's LocalDB connection string. From the repository root, create or update the database with:

```powershell
dotnet ef database update --project .\SkillPledge --startup-project .\SkillPledge
```

Start the app in Development to apply any pending migrations and seed an empty database:

```powershell
dotnet run --project .\SkillPledge --launch-profile http
```

Open `http://localhost:5199/Projects` to browse the demo projects, then open a project card to view its details and pledges. The development seeder creates `student.one@skillpledge.local` and `student.two@skillpledge.local` through ASP.NET Core Identity; it prints their generated demo password in the startup console only when it seeds an empty database.