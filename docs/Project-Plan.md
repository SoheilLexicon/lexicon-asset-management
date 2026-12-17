# Asset Management — Module 9 final project

Purpose: Keep track of company IT equipment. Target: IT support staff and inventory administrators.

MVP:
- Register/login based on ASP.NET Core Identity.
- Admin: create, read, update and delete assets.
- User: view and search assets.
- Assets contain brand, model, equipment type, purchase date, office/category and status.
- SQL Server database with assets and categories (one-to-many), plus built-in Identity tables.
- Responsive web pages and a small authorized read-only JSON API.
- README, sitemap, wireframe, class/use case and ER diagrams, and a tested demo.

Architecture: C# ASP.NET Core MVC with Razor/Bootstrap, EF Core, SQL Express, Identity and an API in the same project. MVC was chosen provisionally to use the course's November MVC/Identity examples and minimize deadline risk. React can be added if required, but the teacher permits MVC.

Plan: build minimal schema and migrations, role-protected CRUD, dashboard/search, API, test, documentation, rehearsal. Separate database Lexicon_AssetManagement_Final; do not touch earlier school databases.

Presentation: introduction 2 min; planning and design 3; technology/code 3; demo 5; reflection 3; Q&A 2. State actual AI assistance honestly.


## Timeline and task sequence

The course's final-project week is 14–18 December 2026. The sequence below describes the project work and its dependencies; it does not claim that individual phases were completed on earlier undocumented dates.

| Phase | Tasks | Dependency | Recorded milestone |
| --- | --- | --- | --- |
| Planning | Define users, requirements and scope; sketch navigation and data model | Course brief | Design documented |
| Implementation | Configure SQL and Identity; create models, migrations, MVC views, CRUD, API and dashboard | Planning | Working prototype committed on 17 Dec |
| Verification | Test registration, authorization, CRUD, API, database persistence and responsive layout | Implementation | Test evidence recorded on 17 Dec |
| Submission preparation | README, diagrams, speaking notes, Release reserve and backup | Verification | Prepared on 17 Dec |
| Presentation | Confirm Teams slot, make GitHub accessible, rehearse and demonstrate | Submission preparation | Target 18 Dec, slot to be confirmed |

The focus is a small working course prototype rather than adding new features before the deadline. The public GitHub repository was published and verified on 17 Dec. Local HTTPS trust and homepage access were verified on 17 Dec. Remaining tasks: confirm the Teams slot and rehearse the demonstration.
