\# 🚀 StockPilot



\### Inventory \& Sales Management System



!\[C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge)

!\[.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge)

!\[SQL Server](https://img.shields.io/badge/SQL\_Server-CC2927?style=for-the-badge)

!\[Windows Forms](https://img.shields.io/badge/Windows\_Forms-0078D4?style=for-the-badge)

!\[Version](https://img.shields.io/badge/Version-1.0.0-success?style=for-the-badge)



\## 📌 Project Overview



StockPilot is a modern Windows desktop application designed

to simplify inventory tracking, product management, customer

management, sales operations, and business reporting.



Built with C#, .NET 10, Windows Forms, and SQL Server,

the application follows a four-layer architecture to promote

maintainability, separation of concerns, and code reusability.



\## 📸 Application Preview



\### Dashboard



Real-time inventory metrics, sales statistics, category

distribution, and critical stock indicators.



!\[Dashboard](screenshots/dashboard.png)



\### Product Management



Create, update, search, activate, and deactivate products.

Monitor stock quantities, purchase prices, and selling prices.



!\[Products](screenshots/products.png)



\### Category Management



Organize products into categories and manage category status.



!\[Categories](screenshots/categories.png)



\### Stock Movements



Track incoming and outgoing inventory with detailed

transaction history and insufficient stock validation.



!\[Stock Movements](screenshots/stock-movements.png)



\### Customer Management



Manage customer information, search records, and control

customer account status.



!\[Customers](screenshots/customers.png)



\### Sales Management



Create sales transactions, manage shopping carts,

generate receipts, and cancel sales with automatic

stock restoration.



!\[Sales](screenshots/sales.png)



\### Reports \& Analytics



Generate inventory and business reports and export

results to Excel and CSV formats.



!\[Reports](screenshots/reports.png)



\## ✨ Key Features



\- Modern Windows Forms user interface

\- Inventory dashboard and business metrics

\- Product and category management

\- Customer management

\- Stock entry and exit operations

\- Automatic opening stock records

\- Critical stock monitoring

\- Insufficient stock validation

\- Shopping cart and sales transactions

\- Sales receipt generation

\- Sales cancellation and automatic stock restoration

\- Business reporting

\- Excel and CSV export

\- Search and filtering capabilities

\- Active and inactive record management



\## 🛠️ Technology Stack



| Technology | Purpose |

|------------|---------|

| C# | Application development |

| .NET 10 | Application framework |

| Windows Forms | Desktop user interface |

| SQL Server | Relational database |

| ADO.NET | Database operations |

| Microsoft.Data.SqlClient | SQL Server connectivity |

| Git | Version control |

| Visual Studio | Development environment |



\## 🏗️ Software Architecture



StockPilot follows a four-layer architecture.



```mermaid

flowchart TD

&#x20;   UI\["Presentation Layer - StockPilot.UI"]

&#x20;   BL\["Business Layer - StockPilot.Business"]

&#x20;   DAL\["Data Access Layer - StockPilot.DataAccess"]

&#x20;   DB\[("SQL Server - StockPilotDB")]

&#x20;   ENT\["Shared Models - StockPilot.Entities"]



&#x20;   UI --> BL

&#x20;   BL --> DAL

&#x20;   DAL --> DB



&#x20;   UI -.-> ENT

&#x20;   BL -.-> ENT

&#x20;   DAL -.-> ENT

```



\### Presentation Layer



Responsible for the user interface, user interactions,

forms, and visual presentation.



\### Business Layer



Handles business rules, validation, and application services.



\### Data Access Layer



Manages database connections, repositories,

SQL queries, and database transactions.



\### Entities Layer



Contains shared data models and domain entities.



\## 📂 Project Structure



```text

StockPilot/

├── StockPilot.Business/

│   └── Services/

├── StockPilot.DataAccess/

│   ├── Database/

│   └── Repositories/

├── StockPilot.Entities/

│   └── Models/

├── StockPilot.UI/

│   ├── Controls/

│   └── Theme/

├── database/

│   └── StockPilotDB.sql

├── screenshots/

├── .gitignore

├── README.md

└── StockPilotModern.slnx

```



\## 🗄️ Database Design



The application uses a relational SQL Server database

to manage inventory and sales operations.



Main database entities:



\- Products

\- Categories

\- Customers

\- Stock Movements

\- Sales

\- Sale Items



The database setup script is available in:



`database/StockPilotDB.sql`



\## 🔒 Business Rules \& Data Integrity



\- Stock quantities cannot become negative.

\- Opening stock is recorded in stock movement history.

\- Sales transactions reduce available inventory.

\- Cancelled sales restore the corresponding stock.

\- Duplicate sales cancellation is prevented.

\- Critical stock levels are monitored.

\- Required fields are validated.

\- SQL transactions are used for relevant operations.



\## ⚙️ Getting Started



\### Prerequisites



\- Windows operating system

\- Visual Studio with .NET desktop development workload

\- .NET 10 SDK

\- SQL Server or SQL Server Express

\- SQL Server Management Studio (SSMS)



\### 1. Clone the Repository



```bash

git clone https://github.com/yildizulal/StockPilot.git

cd StockPilot

```



\### 2. Configure the Database



Open SQL Server Management Studio and execute:



`database/StockPilotDB.sql`



Use a new database environment for initial setup.



\### 3. Configure the Connection String



Open:



`StockPilot.DataAccess/Database/DbConnectionFactory.cs`



Update the SQL Server connection string according to

your local environment.



The default configuration uses Windows Authentication

and a local SQL Server Express instance.



\### 4. Open the Solution



Open `StockPilotModern.slnx` in Visual Studio.



\- Restore NuGet packages.

\- Set StockPilot.UI as the startup project.

\- Build the solution.

\- Press F5 to run the application.



\## 🧪 Testing



Manual functional testing has been performed for:



\- Application startup and database connectivity

\- Product creation

\- Category management

\- Customer management

\- Opening stock records

\- Insufficient stock validation

\- Sales transactions

\- Sales cancellation

\- Stock restoration

\- Report generation

\- Excel and CSV exports



Fresh database installation and additional edge-case

testing remain to be verified.



\## 🎯 Project Objectives



This project was developed to demonstrate practical

experience in:



\- Object-oriented programming

\- Layered software architecture

\- Relational database design

\- Repository-based data access

\- Business logic implementation

\- Desktop application development

\- Inventory and sales management workflows

\- Version control with Git



\## 👩‍💻 Developer



\*\*Zülal Yıldız\*\*



Software Developer



\- GitHub: https://github.com/yildizulal

\- Portfolio: https://zulalyildizagency.com



\---



\*\*StockPilot — Inventory made simple.\*\*

