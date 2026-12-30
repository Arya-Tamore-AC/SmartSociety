# Smart Society (ASP.NET Core MVC, .NET 10, C# 13, MySQL)

## Run
1. Install the .NET 10 SDK and MySQL 8.
2. Set your MySQL password in `appsettings.json`.
3. In this folder:
       dotnet tool install --global dotnet-ef
       dotnet restore
       dotnet ef migrations add InitialCreate
       dotnet ef database update
       dotnet dev-certs https --trust
       dotnet run
4. Sign in as admin@society.local / Admin@12345 (demo only: change `Seed` before first run).

Setup order: Admin adds Residents, Tenants, Guards, then Flats, then assigns tenants.

## Visitor photo flow
1. Guard submits a multipart form with the photo.
2. Server checks size (2 MB) and the file's first bytes (JPG/PNG).
3. It saves under a random name in `App_Data/VisitorPhotos/`; MySQL stores only that name.
4. Pages load `/Visitors/Photo/{id}`, which checks who is asking before returning the file.
Back up `App_Data` with the database, and keep it when redeploying.

## Visitor flow
Pending -> occupant approves or rejects -> guard records entry -> guard, admin or occupant marks exit.
Changing a flat's occupant rejects its visitors who have not entered.

## Structure
Models (entities, enums), Data (DbContext, seed), ViewModels (validated form input), Services (photos, access rules), Controllers, Views.
No separate repositories or DTOs: DbContext already works as the repository, and there is no public API.

## Security
Identity password hashing, 5-attempt lockout, role and record checks, anti-forgery tokens, 20-minute sliding login session,
validation on server (annotations) and browser (jQuery unobtrusive, regex). Payments are simulated; no gateway.
