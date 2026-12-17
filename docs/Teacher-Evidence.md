# Course evidence review — 2026-12-17

## Recordings checked today (sampled frames, not a full audio transcript)
- 2 Nov morning: group meeting visible; no technical slides at five sampled positions.
- 2 Nov afternoon, 46:54–81:10: SQL Server, CREATE DATABASE space_port, rockets table, integer primary key and VARCHAR columns.
- 3 Nov afternoon, 17:45–49:57: INSERT, SELECT, filtering with WHERE, UPDATE, rocket_crew table with foreign key and an invalid-key example.
- 4 Nov morning, 05:34–33:28: foreign keys, referential integrity, INNER JOIN.
- 4 Nov afternoon, 06:48–51:01: Microsoft.Data.SqlClient, connection string, SqlConnection, SqlCommand, ExecuteReader and connection troubleshooting.
- 5 Nov morning, 05:44–34:24: SELECT and reader loop, INSERT from console input. Interpolated SQL was shown; for user inputs our app will instead use EF Core parameterization.


## Additional EF Core video review: 9–11 November (six recordings, five sparse frames each)

| Recording | Visible evidence | Corresponding final-project implementation |
| --- | --- | --- |
| 9 Nov AM | 05:18 NuGet package search; 14:10 ORM/table-to-class concept; 23:01 basic DbContext; 31:53 EF SQL Server package | Asset and Category models; ApplicationDbContext; EF SQL Server provider |
| 9 Nov PM | 08:39 model classes correspond to tables; migrations; 37:29 class/entry-point errors; 51:54 EF-related package troubleshooting | EF migrations and public model types; clean build recorded in test results |
| 10 Nov AM | 26:38 context object and Rocket instance; 46:07 Rocket table displayed | Context service injected in AssetsController; Asset maps to Assets |
| 10 Nov PM | 05:22 Add and SaveChanges; 14:19 saved rocket rows; 40:16 FirstOrDefault, Find, Where and ToList | Create saves via Add and SaveChangesAsync; list/search via Where and ToListAsync; edit/delete via FindAsync or FirstOrDefaultAsync |
| 11 Nov AM | 42:03 migration creating the RocketCrews table with RocketId | Asset and Category migration with CategoryId foreign key |
| 11 Nov PM | 12:28 related crew records; 20:15 collection navigation property; 28:03 Include and FirstOrDefault | Category.Assets collection and Asset.Category navigation; Include(a => a.Category) in AssetsController |

The course's console application and the final web project use related EF Core concepts, but the implementations are not identical. The web project uses injected context, asynchronous methods, Identity role checks, form validation, and an isolated project database. Only visual samples were inspected here, not full recordings or their audio.
Prior recorded evidence in adjacent WebAppAPI1, WebAppMVC1 and WebAppMVC1Users folders:
- 16–17 Nov: ASP.NET Core Web API, controller/action, EF DbContext and DbSet, SQL Server.
- 18 Nov: MVC, controllers, views, model and form handling.
- 23–25 Nov: Identity authentication, RBAC, UserManager, RoleManager, relationship concepts, Razor, role assignment.

Evidence is from selected frames and prior dated teaching notes. Do not claim every recording was watched in full.
