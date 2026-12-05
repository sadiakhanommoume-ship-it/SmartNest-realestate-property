# SmartNest - AI-Integrated Real Estate & Property Recommendation System

Layered ASP.NET Core 8 solution (same format as CRM.slnx).

| Solution folder | Project | Job |
|---|---|---|
| API | SmartNest.API | Web API (JWT) - optional, for Postman/mobile later |
| Business | SmartNest.Facade | Business rules (Auth, Agent, Admin, MasterData ...) |
| Library | SmartNest.DataAccess | DbContext, migrations, seeding |
| Library | SmartNest.Entities | Database tables (Models), Enums, DTOs |
| Library | SmartNest.Framework | Constants, settings, ServiceResult helper |
| Presentation | SmartNest.Web.UI | MVC website (main project): Home, Login, Register, Admin panel |

Main flow: Web.UI -> Facade -> DataAccess -> SQL Server
Set SmartNest.Web.UI as the startup project.

Default admin (seeded): admin@smartnest.com / Admin@12345  (change in Web.UI appsettings.json)

Migration commands (Package Manager Console):
  Add-Migration <Name> -Project SmartNest.DataAccess -StartupProject SmartNest.Web.UI
  Update-Database -Project SmartNest.DataAccess -StartupProject SmartNest.Web.UI

Database: 41 tables, see DATABASE_TABLES.md
