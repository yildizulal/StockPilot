<h1 align="center">🚀 StockPilot</h1>

<h3 align="center">Inventory & Sales Management System</h3>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge" alt="C#">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge" alt=".NET">
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge" alt="SQL Server">
  <img src="https://img.shields.io/badge/Windows_Forms-0078D4?style=for-the-badge" alt="Windows Forms">
  <img src="https://img.shields.io/badge/Version-1.0.0-16A34A?style=for-the-badge" alt="Version">
</p>

<p align="center">
  A modern desktop application for inventory tracking, sales management,
  customer operations, and business analytics.
</p>

---

## 📌 Project Overview

StockPilot is a Windows desktop application designed to simplify inventory
and sales management through a centralized and user-friendly interface.

Developed using C#, .NET 10, Windows Forms, and SQL Server, the application
implements a four-layer architecture focused on maintainability,
separation of concerns, and reusable business logic.

## 🖥️ Application Preview

### Dashboard

Monitor inventory performance, sales revenue, stock values,
category distribution, and critical stock levels.

<p align="center">
  <img src="./screenshots/dashboard.png" alt="StockPilot Dashboard" width="100%">
</p>

### Product Management

Create, update, search, activate, and deactivate products.
Manage purchase prices, selling prices, and inventory quantities.

<p align="center">
  <img src="./screenshots/products.png" alt="Product Management" width="100%">
</p>

### Category Management

Organize products into categories with search,
validation, and active/inactive status management.

<p align="center">
  <img src="./screenshots/categories.png" alt="Category Management" width="100%">
</p>

### Stock Movement Management

Track incoming and outgoing stock, monitor transaction history,
and prevent insufficient stock operations.

<p align="center">
  <img src="./screenshots/stock-movements.png" alt="Stock Movements" width="100%">
</p>

### Customer Management

Create and update customer records, search customer information,
and manage account status.

<p align="center">
  <img src="./screenshots/customers.png" alt="Customer Management" width="100%">
</p>

### Sales Management

Manage shopping carts, complete sales transactions,
generate receipts, and cancel sales with automatic stock restoration.

<p align="center">
  <img src="./screenshots/sales.png" alt="Sales Management" width="100%">
</p>

### Reports & Analytics

Generate business reports, analyze inventory data,
and export results to Excel and CSV files.

<p align="center">
  <img src="./screenshots/reports.png" alt="Reports and Analytics" width="100%">
</p>

---

## ✨ Key Features

| Module | Features |
| :--- | :--- |
| Dashboard | Inventory metrics, revenue statistics, category distribution |
| Products | Product creation, updates, search, status management |
| Categories | Category organization and management |
| Stock Movements | Stock entry, stock exit, transaction history |
| Customers | Customer records, search, account status |
| Sales | Shopping cart, sales transactions, receipt generation |
| Sales Cancellation | Automatic stock restoration |
| Reports | Inventory and business analytics |
| Data Export | Excel and CSV export |
| Validation | Required field and insufficient stock validation |

---

## 🛠️ Technology Stack

| Technology | Purpose |
| :--- | :--- |
| C# | Primary programming language |
| .NET 10 | Application framework |
| Windows Forms | Desktop user interface |
| SQL Server | Relational database |
| ADO.NET | Database access |
| Microsoft.Data.SqlClient | SQL Server connectivity |
| Visual Studio | Development environment |
| Git & GitHub | Version control |

---

## 🏗️ Software Architecture

StockPilot follows a four-layer architecture to separate
presentation, business logic, data access, and domain models.

```mermaid
flowchart TD
    UI["Presentation Layer - StockPilot.UI"]
    BL["Business Layer - StockPilot.Business"]
    DAL["Data Access Layer - StockPilot.DataAccess"]
    DB[("SQL Server - StockPilotDB")]
    ENT["Entities Layer - Shared Models"]

    UI --> BL
    BL --> DAL
    DAL --> DB

    UI -.-> ENT
    BL -.-> ENT
    DAL -.-> ENT
```

### Presentation Layer

Responsible for Windows Forms, user interactions,
custom controls, and visual presentation.

### Business Layer

Handles application services, business rules,
validation, and operational workflows.

### Data Access Layer

Manages SQL queries, database connections,
repositories, and transactions.

### Entities Layer

Contains shared domain entities and data models.

---

## 📂 Project Structure

```text
StockPilot/
│
├── StockPilot.Business/
│   └── Services/
│
├── StockPilot.DataAccess/
│   ├── Database/
│   └── Repositories/
│
├── StockPilot.Entities/
│   └── Models/
│
├── StockPilot.UI/
│   ├── Controls/
│   └── Theme/
│
├── database/
│   └── StockPilotDB.sql
│
├── screenshots/
│
├── .gitignore
├── README.md
└── StockPilotModern.slnx
```

---

## 🗄️ Database Design

StockPilot uses a relational SQL Server database
to manage inventory, customer, and sales operations.

The main database entities are:

- Products
- Categories
- Customers
- Stock Movements
- Sales
- Sale Items

The database setup script is available at:

[StockPilotDB.sql](./database/StockPilotDB.sql)

---

## 🔒 Business Rules & Data Integrity

- Opening stock quantities are recorded in stock movement history.
- Insufficient stock operations are rejected.
- Completed sales reduce available inventory.
- Cancelled sales restore the corresponding stock quantities.
- Duplicate sales cancellation is prevented.
- Critical stock levels are monitored.
- Required fields are validated.
- SQL transactions are used for relevant database operations.

---

## ⚙️ Getting Started

### Prerequisites

- Windows operating system
- Visual Studio with .NET desktop development workload
- .NET 10 SDK
- SQL Server or SQL Server Express
- SQL Server Management Studio (SSMS)

### 1. Clone the Repository

```bash
git clone https://github.com/yildizulal/StockPilot.git
cd StockPilot
```

### 2. Configure the Database

Open SQL Server Management Studio and execute the database
setup script in a new database environment.

```text
database/StockPilotDB.sql
```

### 3. Configure the Connection String

Open the following file:

```text
StockPilot.DataAccess/Database/DbConnectionFactory.cs
```

Update the connection string according to your SQL Server
configuration.

The default configuration uses a local SQL Server Express
instance with Windows Authentication.

### 4. Run the Application

1. Open `StockPilotModern.slnx` in Visual Studio.
2. Restore NuGet packages.
3. Set `StockPilot.UI` as the startup project.
4. Build the solution.
5. Press F5 to run the application.

---

## 🧪 Testing

Manual functional testing has been performed for:

- Application startup
- SQL Server connectivity
- Product creation
- Category management
- Customer management
- Automatic opening stock records
- Insufficient stock validation
- Sales transactions
- Sales receipt generation
- Sales cancellation
- Automatic stock restoration
- Report generation
- Excel and CSV exports

Fresh database installation and additional edge-case
testing remain to be verified.

---

## 🎯 Project Objectives

This project demonstrates practical experience in:

- C# and .NET application development
- Object-oriented programming
- Layered software architecture
- Repository-based data access
- Relational database design
- SQL transaction management
- Business logic implementation
- Desktop user interface development
- Inventory and sales workflows
- Git version control

---

## 👩‍💻 Developer

<h3>Zülal Yıldız</h3>

Software Developer

<p>
  <a href="https://github.com/yildizulal">
    <img src="https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub">
  </a>
  <a href="https://zulalyildizagency.com">
    <img src="https://img.shields.io/badge/Portfolio-2563EB?style=for-the-badge&logo=googlechrome&logoColor=white" alt="Portfolio">
  </a>
</p>

---

<p align="center">
  <strong>StockPilot — Inventory made simple.</strong>
</p>
