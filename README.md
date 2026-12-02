# StockPilot

Windows desktop inventory and sales management application built with C#, .NET 10, Windows Forms and SQL Server.

## Features
- Dashboard and critical stock indicators
- Product, category and customer management
- Stock movements and opening stock audit entries
- Transactional sales and cancellation with stock restoration
- Sales receipts and inventory, category, stock movement and sales reports
- Excel and CSV report exports

## Architecture
- `StockPilot.Entities`: domain models
- `StockPilot.DataAccess`: SQL repositories and connection factory
- `StockPilot.Business`: validation, services and exports
- `StockPilot.UI`: Windows Forms interface

## Setup
1. Install Visual Studio with .NET desktop development and .NET 10 SDK, plus SQL Server Express and SSMS.
2. For a new database, execute `database/StockPilotDB.sql` in SSMS. For an existing database, back it up first; the script is a reconstructed fresh-install schema, not a migration.
3. Open `StockPilotModern.slnx`, restore NuGet packages, set `StockPilot.UI` as startup project, and build/run.
4. Default connection: `localhost\SQLEXPRESS`, database `StockPilotDB`, Windows authentication. Override with the `STOCKPILOT_CONNECTION_STRING` environment variable before starting Visual Studio. Do not commit credentials. TrustServerCertificate is intended for local development.

## Manual acceptance tests
Use a disposable database. Create a category, a product with opening stock 10 and a customer. Verify an IN movement of 10. Sell 3 units; stock must become 7 and an OUT movement must appear. Attempt to sell 8; stock must remain 7. Cancel the first sale; stock must return to 10 and an IN movement must appear. Repeated cancellation must fail. Check dashboard, receipt, date filters and Excel/CSV exports. Restart the application and verify persistence. Test database connection failure separately.

## Verification status
Source review and portability fixes only; Windows build, NuGet restore, SQL execution and UI acceptance tests remain to be performed. Existing package versions retained.
