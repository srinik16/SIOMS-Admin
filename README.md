# ?? Product Management Portal (SIOMSAdmin)

An admin UI for inventory managers to create and manage products. Built with .NET 8, ASP.NET Core MVC (Razor Views), EF Core, Bootstrap, and Repository Pattern.

## ?? Features
- CRUD: list, create, edit, delete products
- Search by product name or category
- Low stock UI warning when `StockQuantity < 10`
- Unique product name validation (server-side + DB index)
- Automatic `CreatedDate` on insert
- Cookie-based login; product pages require authentication
- Clean DI + Repository abstraction

## ?? Tech Stack
- .NET 8, ASP.NET Core MVC (Razor Views)
- EF Core SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`)
- Bootstrap 5 (layout and styling)
- xUnit tests with a fake repository

## ??? Solution Structure
- `Controllers/` — `ProductController`, `AccountController`, `HomeController`
- `Views/Product/` — `Index`, `Create`, `Edit`, `Details`
- `Views/Account/` — `Login`, `AccessDenied`
- `Views/Shared/_Layout.cshtml` — Navbar with logo and title
- `Models/Product.cs` — Domain model with data annotations
- `Data/ApplicationDbContext.cs` — EF Core DbContext
- `Repositories/` — `IProductRepository`, `ProductRepository`
- `wwwroot/images/logo.png` — Placeholder logo
- `SIOMSAdmin.Tests/` — Unit tests and fakes

## ?? Authentication
- Cookie authentication with login at `/Account/Login`
- Default credentials (demo only):
  - Username: `manager`
  - Password: `Password123!`
- All `ProductController` actions are protected with `[Authorize]`

To change demo credentials: update constants in `Controllers/AccountController.cs`.

## ?? Domain & Business Rules
- `Product` properties:
  - `ProductId (int)`
  - `Name (required, unique)`
  - `Category (string?)`
  - `UnitPrice (decimal > 0)`
  - `StockQuantity (int ? 0)`
  - `CreatedDate (DateTime)`
- Rules:
  - Unique name enforced with a unique index and runtime check
  - `UnitPrice > 0`, `StockQuantity ? 0` via data annotations
  - Low stock warning badge on list (`StockQuantity < 10`)
  - `CreatedDate` set automatically on insert (repository and DB default)

## ?? Configuration
- Connection string in `appsettings.json` under `ConnectionStrings:SIOMSdb`
- Default uses LocalDB:
```
Server=(localdb)\\mssqllocaldb;Database=SIOMSdb;Trusted_Connection=True;MultipleActiveResultSets=true
```
- Startup is configured for SQL Server in `Program.cs` using `AddDbContext<ApplicationDbContext>`
- Database auto-create is disabled; use migrations to create/update schema

## ??? Database (EF Core)
- Create migrations and update DB (optional, recommended):
```
dotnet tool install --global dotnet-ef
cd SIOMSAdmin
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## ??? Run the App
From the project directory:
```
dotnet restore
dotnet build
dotnet run
```
Then open: `https://localhost:xxxx/`

Home route points to `Product/Index` (requires login).

## ?? Tests
- Location: `SIOMSAdmin.Tests`
- Approach: unit tests with an in-memory fake repository (no real DB)
- Run:
```
dotnet test SIOMSAdmin.Tests/SIOMSAdmin.Tests.csproj
```

## ?? Patterns & Notes
- Repository Pattern with DI: `IProductRepository` registered in `Program.cs`
- Validation: data annotations on `Product` and uniqueness checks in controller
- UI: Bootstrap `table-hover`, subtle outline buttons, and header/logo
- Edit preserves `CreatedDate` by loading and updating only mutable fields

## ?? Security Notes
- Demo login is hard-coded for simplicity. Replace with ASP.NET Core Identity or a real user store for production.
- Always validate inputs server-side (already enabled with data annotations and model state checks).

## ?? License
This project is for demonstration and learning purposes. Replace demo credentials and validate security settings before production use.
