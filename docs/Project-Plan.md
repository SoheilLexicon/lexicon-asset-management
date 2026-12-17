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
