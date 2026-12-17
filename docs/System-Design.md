# System design

## Sitemap

- Home / Dashboard
  - Login
  - Register
  - Equipment list / search (authenticated)
    - Add equipment (Admin)
    - Edit equipment (Admin)
    - Delete confirmation (Admin)
  - Account management / Logout

## Wireframe (desktop)

    +---------------------------------------------------+
    | Asset Management    Home   Equipment     Account |
    +---------------------------------------------------+
    | Dashboard: [Total] [Available] [Assigned] [Repair]|
    |                                                   |
    | View equipment                                    |
    +---------------------------------------------------+

    +---------------------------------------------------+
    | Equipment                        [+ Add] (Admin)  |
    | [Search brand, model, office] [Search] [Clear]    |
    | Category | Model | Office | Price | Status | Edit |
    | Laptop   | ...   | Lund   | ...   | ...    | ...  |
    +---------------------------------------------------+

On mobile: the dashboard uses two columns of cards, and the equipment table can scroll horizontally.

## Class diagram

~~~mermaid
classDiagram
class Asset {
  +int Id
  +string Brand
  +string Model
  +string Office
  +DateTime PurchaseDate
  +decimal PriceSEK
  +string Status
  +int CategoryId
}
class Category {
  +int Id
  +string Name
}
class ApplicationDbContext
class AssetsController
class AssetsApiController
Category "1" --> "0..*" Asset
AssetsController --> ApplicationDbContext
AssetsApiController --> ApplicationDbContext
ApplicationDbContext --> Asset
ApplicationDbContext --> Category
~~~

## Use cases

~~~mermaid
flowchart LR
  User[Authenticated user] --> Browse[View inventory]
  User --> Search[Search equipment]
  User --> Dashboard[View dashboard]
  Admin[Administrator] --> Browse
  Admin --> Search
  Admin --> Dashboard
  Admin --> Create[Add equipment]
  Admin --> Edit[Edit equipment]
  Admin --> Delete[Delete equipment]
  Guest[Guest] --> Register[Register]
  Guest --> Login[Login]
~~~

## Entity relationship diagram

~~~mermaid
erDiagram
  CATEGORY ||--o{ ASSET : classifies
  ASPNETUSERS ||--o{ ASPNETUSERROLES : assigned
  ASPNETROLES ||--o{ ASPNETUSERROLES : contains
  CATEGORY {
    int Id PK
    string Name
  }
  ASSET {
    int Id PK
    int CategoryId FK
    string Brand
    string Model
    string Office
    datetime PurchaseDate
    decimal PriceSEK
    string Status
  }
  ASPNETUSERS {
    string Id PK
    string Email
  }
  ASPNETROLES {
    string Id PK
    string Name
  }
  ASPNETUSERROLES {
    string UserId PK, FK
    string RoleId PK, FK
  }
~~~

## Architecture
Browser -> MVC controllers and Razor views -> EF Core DbContext -> SQL Server.
Dashboard JavaScript -> GET /api/assets/summary -> API controller -> EF Core -> SQL Server.
ASP.NET Core Identity handles sign-in and Admin role checks.
