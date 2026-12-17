# IT Asset Management

Lexicon C# .NET Fullstack — Module 9 final project.

A local prototype for tracking company laptops, desktops, phones and other IT equipment by brand, model, office, purchase date, price and status.

## Features
- Register, confirm account and log in using ASP.NET Core Identity.
- Authenticated users can view and search inventory; Admin can also add, edit and delete.
- A responsive Bootstrap interface and dashboard using the JSON summary API.
- SQL Server stores equipment, categories and Identity accounts. Each asset has one category.

## Technologies
C# .NET 10, ASP.NET Core MVC, Razor, Bootstrap, JavaScript, Entity Framework Core, SQL Server Express and ASP.NET Core Identity.

## Installation and local run (PowerShell)

Requirements: .NET 10 SDK and SQL Server Express at localhost\SQLEXPRESS with Windows authentication, or update the DefaultConnection locally to your own development database. The sample connection string is local only.

1. Open a terminal in this project folder.
2. Run:

    dotnet tool restore
    dotnet restore
    dotnet ef database update
    dotnet build
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    dotnet run --no-launch-profile --urls https://localhost:7187

3. Open https://localhost:7187. If the ASP.NET development certificate is not trusted, configure the local development certificate before opening the demo. This is a local application, not a public deployment.

## Development demo

The optional development-only demo seed creates Admin/User roles, three fictional equipment records and two confirmed demo accounts. Set strong unique passwords in ASSET_DEMO_ADMIN_PASSWORD and ASSET_DEMO_USER_PASSWORD in your terminal, then use:

    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    dotnet run --no-launch-profile -- --seed-demo=true

Use the fictional accounts admin@assetdemo.invalid and viewer@assetdemo.invalid with the passwords you set locally. No passwords are stored in the repository. New ordinary registrations get authenticated, non-admin access after local account confirmation.

## API
- GET /api/assets — authenticated inventory JSON.
- GET /api/assets/summary — authenticated dashboard counts.

## Structure
- Models: Asset and Category.
- Data: ApplicationDbContext, migrations, optional development demo seed.
- Controllers: MVC Home and Assets, JSON AssetsApi.
- Views: Razor web pages.
- wwwroot/js/dashboard.js: fetches live dashboard data via the API.
- docs: project plan, course evidence, system design and test notes.

## Tests and limitations

Local smoke tests verified authentication, authorization, registration and local email confirmation, create/edit/delete persistence, search, validation, antiforgery and API access. See docs/Test-Results.md.

The app is a course prototype. Real email delivery, public hosting and production hardening are not implemented. Local development HTTPS was verified on the demonstration workstation on 17 Dec 2026 using normal certificate validation. A different workstation may still need to trust its own ASP.NET development certificate. The app binds to localhost for local demonstration.

## AI use

AI assistance was used to review sampled lecture frames, plan the implementation, produce and review code, and test the application. This is an adaptation of course concepts, not a verbatim copy of the teacher's application.

See the [final submission checklist](docs/Submission-Checklist.md) for a requirement-to-evidence map.
