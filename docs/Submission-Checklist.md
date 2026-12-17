# Final project submission checklist

This checklist maps the presentation and submission requirements to the project evidence. Status as of 17 December 2026.

| Requirement | Evidence | Status |
| --- | --- | --- |
| Working fullstack application | `Program.cs`, MVC controllers, Razor views | Local demo verified |
| Registration and authentication | ASP.NET Core Identity; register, local account confirmation and login | Tested |
| Authorization | Admin-protected write operations; authenticated read access | Tested |
| Relational database and CRUD | `Models/Asset.cs`, `Models/Category.cs`, EF Core migrations, `AssetsController.cs` | Tested on SQL Server Express |
| API | `AssetsApiController.cs` and `wwwroot/js/dashboard.js` | Authenticated JSON endpoints tested |
| Responsive frontend | Bootstrap; responsive navigation and horizontally scrolling equipment table | Static desktop and narrow-screen layout reviewed; interactive mobile testing not verified |
| Project planning, tasks, timeline | [Project plan](Project-Plan.md) | Documented |
| Sitemap, wireframe, UML use cases/class diagram, ERD | [System design](System-Design.md) | Documented |
| Installation and execution instructions | [README](../README.md) | Documented |
| Testing and demonstration | [Test results](Test-Results.md) and [Swedish presentation script](Presentation-Manus-Svenska.md) | Tested locally; normal HTTPS validation passed; rehearsal remains |
| Development reflection and AI use | [Swedish presentation script](Presentation-Manus-Svenska.md) and [README](../README.md) | Speaking prompts; presenter must personalize honestly |
| Accessible GitHub repository | [Public repository](https://github.com/SoheilLexicon/lexicon-asset-management) | Published and verified on 17 Dec |

## Before the presentation

1. Confirm the presentation slot in Teams.
2. Open the local application and the presentation materials.
3. Rehearse Admin and ordinary-user workflows using fictional data.
4. Verify that the GitHub repository is accessible to the teacher.
5. Explain the application and personal learning in your own words.

This is a course prototype. Production deployment, live email delivery and production hardening are not implemented. The reserve Release build uses the same local SQL Server database and .NET 10 runtime; it is not an independent database backup.
