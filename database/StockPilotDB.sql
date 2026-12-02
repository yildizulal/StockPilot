-- Fresh installation only. Existing tables and data are not modified.
IF DB_ID(N'StockPilotDB') IS NULL CREATE DATABASE StockPilotDB;
GO
USE StockPilotDB;
GO
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE dbo.Categories (
 Id int IDENTITY PRIMARY KEY, Name nvarchar(200) NOT NULL UNIQUE,
 Description nvarchar(500) NULL, IsActive bit NOT NULL DEFAULT 1,
 CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products (
 Id int IDENTITY PRIMARY KEY, Name nvarchar(200) NOT NULL, Barcode nvarchar(50) NOT NULL UNIQUE,
 PurchasePrice decimal(18,2) NOT NULL CHECK (PurchasePrice >= 0),
 SalePrice decimal(18,2) NOT NULL CHECK (SalePrice >= 0),
 StockQuantity int NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
 MinimumStockLevel int NOT NULL DEFAULT 0 CHECK (MinimumStockLevel >= 0),
 CategoryId int NOT NULL REFERENCES dbo.Categories(Id),
 IsActive bit NOT NULL DEFAULT 1, CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
 CustomerId int IDENTITY PRIMARY KEY, FullName nvarchar(150) NOT NULL,
 Email nvarchar(150) NULL, Phone nvarchar(30) NULL, Address nvarchar(500) NULL,
 IsActive bit NOT NULL DEFAULT 1, CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
CREATE TABLE dbo.Sales (
 SaleId int IDENTITY PRIMARY KEY, CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
 SaleDate datetime2 NOT NULL DEFAULT SYSUTCDATETIME(), TotalAmount decimal(18,2) NOT NULL CHECK (TotalAmount >= 0),
 Status nvarchar(20) NOT NULL DEFAULT 'Completed' CHECK (Status IN ('Completed','Cancelled')),
 CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.SaleItems', N'U') IS NULL
CREATE TABLE dbo.SaleItems (
 SaleItemId int IDENTITY PRIMARY KEY, SaleId int NOT NULL REFERENCES dbo.Sales(SaleId),
 ProductId int NOT NULL REFERENCES dbo.Products(Id), Quantity int NOT NULL CHECK (Quantity > 0),
 UnitPrice decimal(18,2) NOT NULL CHECK (UnitPrice >= 0), UNIQUE(SaleId, ProductId)
);
IF OBJECT_ID(N'dbo.StockMovements', N'U') IS NULL
CREATE TABLE dbo.StockMovements (
 Id int IDENTITY PRIMARY KEY, ProductId int NOT NULL REFERENCES dbo.Products(Id),
 MovementType nvarchar(10) NOT NULL CHECK (MovementType IN ('IN','OUT')),
 Quantity int NOT NULL CHECK (Quantity > 0), Description nvarchar(500) NULL,
 CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
