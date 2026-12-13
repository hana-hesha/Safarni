# Setup Guide

## Requirements
Windows + Visual Studio 2022 (ASP.NET workload), .NET 8 SDK (or .NET 10: change `TargetFramework` in all four `.csproj` and bump the EF/JwtBearer package versions to match), SQL Server (LocalDB comes with Visual Studio, or SQL Server Express).

## 1. Open and build
Open `Safarni.sln`, Build → Rebuild Solution. **This code was written without access to a compiler, so expect to fix a few compile errors; send them to me and I will correct them.**

## 2. Run the algorithm tests
Test Explorer → Run All (or `dotnet test`).

## 3. Configure the API
1. JWT key (never commit it). In a terminal inside `Backend/Safarni.API`:
   `dotnet user-secrets set "Jwt:Key" "put-a-random-string-of-at-least-32-characters-here"`
   (Visual Studio: right-click the API project → Manage User Secrets.)
2. Database: edit `ConnectionStrings:DefaultConnection` in `appsettings.json` (default is LocalDB `SafarniDb`). For SQL Server Express use e.g. `Server=.\\SQLEXPRESS;Database=SafarniDb;Trusted_Connection=True;TrustServerCertificate=True`.
3. Routing: `Routing:Provider` = `Osrm` (default, falls back to a flagged estimate on failure) or `Estimate` (always straight-line estimate, works offline). `Routing:OsrmBaseUrl` can point to your own OSRM server.
4. CORS: `Cors:Origins` must contain the address you serve the frontend from.

## 4. Create the database
Option A (quick, first run): start the API; `Database:AutoMigrate` is true, and with no migrations present it calls `EnsureCreated()`, which creates the tables and the seed data.
Option B (proper EF migrations, recommended for the project report): in Package Manager Console (Default project = Safarni.Infrastructure, Startup project = Safarni.API):
`Add-Migration InitialCreate -Project Safarni.Infrastructure -StartupProject Safarni.API`
then run the API (it calls `Migrate()`) or `Update-Database`. If you used Option A first, drop the database before Option B.

## 5. Run
Set `Safarni.API` as startup project and press F5 (Swagger opens at `https://localhost:7001/swagger`). If the port differs, change `API_BASE_URL` in `Frontend/js/config.js`.
Frontend: `cd Frontend && python -m http.server 5500`, open `http://localhost:5500`.
Register an account, then: Cities → Cairo → Explore → add places → Create trip → Optimize route.

## Add the official logo later
Edit only `Layout.logoHtml()` in `Frontend/js/navigation.js`; put the file in `Frontend/assets/logo/`.

## External services
OpenStreetMap tiles and OSRM public server (route geometry in the browser + cost matrix in the API) are third-party, rate-limited and not guaranteed. Leaflet, Bootstrap, Chart.js and fonts load from public CDNs, so the frontend needs internet access.


## Adding cities, places and photos

- Cities and places are defined in `Backend/Safarni.Infrastructure/Data/SeedData.cs`.
- On every start the API runs `SeedSync`, which adds seed cities and places that are missing from an existing database and fills empty image paths. It never deletes users, trips or routes, and never overwrites an image path you changed.
- Photos are not stored in the database. Each city and place points to a file under `Frontend/assets/images/`. See `Documentation/IMAGES_GUIDE.md` for every file name and `Documentation/IMAGE_CREDITS.md` to record sources and licences.
