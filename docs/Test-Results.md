# Local test results — 2026-12-17

- Build on .NET 10.0.401: passed, zero warnings and zero errors after package upgrade to 10.0.16.
- New SQL Express database Lexicon_AssetManagement_Final created; two migrations applied; four categories, Identity tables, asset table and foreign key verified.
- Anonymous homepage and registration page: passed.
- Anonymous inventory and API blocked: passed.
- User sign-in and read API: passed.
- User denied access to create/edit/delete: passed.
- Admin sign-in: passed.
- Admin create and read persisted (including decimal 123.45): passed.
- Invalid category and missing antiforgery token rejected: passed.
- Admin update, search and delete: passed.
- Dashboard loads API script: passed; endpoint returned JSON.
- New registration, local confirmation link, login and ordinary access: passed.
- Temporary QA asset and registration test account removed; three fictional sample assets remain.
- First form-post test lacked Razor hidden culture fields; repeated with the actual form fields, then passed.
- During initial testing, the development certificate was untrusted; automated local loopback HTTPS tests bypassed certificate verification in the test client only.
- Desktop public homepage screenshot visually reviewed. Authenticated inventory HTML was fetched after real Admin login and rendered with its served CSS in a static desktop preview at 1280px and an iframe at a 390px mobile viewport. Both layouts are readable; the table uses intentional horizontal scrolling on mobile. Scripts and antiforgery tokens were removed from the static preview, so interactive mobile browser behavior was not verified. Public deployment and actual email delivery are out of scope.

- Final build recheck on 17 Dec: zero errors and zero warnings. SQL Express running; local HTTPS homepage returned HTTP 200.
- Final Admin/User login recheck: both passed; Admin controls visible only for Admin; API returned total 3, available 1, assigned 1, repair 1.
- Final HTTPS readiness check on 17 Dec: the existing localhost ASP.NET development certificate is now trusted (dotnet dev-certs https --check --trust returned exit code 0). The running homepage returned HTTP 200 using curl with normal TLS certificate validation enabled (exit code 0). No application code or certificate-validation settings were changed.

- Release reserve publish tested on a separate local HTTPS port: homepage HTTP 200, ordinary-user sign-in passed, SQL summary returned three sample assets. The temporary reserve test process was stopped without stopping the main app. The reserve still requires the installed .NET runtime, local SQL Express and development certificate.

- GitHub publication verified on 17 Dec: public repository under SoheilLexicon, main branch uploaded successfully, remote and local source commit matched, and README/checklist could be retrieved from the public repo.

- Clean-clone verification: cloned the public repository to a separate directory, restored local EF tooling and NuGet packages, built with zero warnings and zero errors, and listed both migrations. Matched dotnet-ef to the EF Core runtime (10.0.16). Applied the two migrations to a new uniquely named temporary SQL Express QA database, verified Identity/Assets/Categories tables and four seeded categories. Removed only the newly created QA database after the test; original demonstration database left unchanged.

## Presentation-day verification - 2026-12-18

- Rebuilt the existing project: zero errors and zero warnings.
- SQL Server Express was running; the original demonstration database contained three fictional assets, four categories and two applied migrations. Read-only verification; no database changes.
- Restarted the application on localhost after it was found stopped. The trusted local ASP.NET development certificate passed the check, and the homepage returned HTTP 200 with normal TLS validation. Anonymous API access returned HTTP 401.
- Confirmed the listening addresses were loopback only (127.0.0.1 and ::1).
- Confirmed the public GitHub main branch matched the previously published local source before this documentation update. No application code was changed.
