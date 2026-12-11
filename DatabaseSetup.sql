
CREATE DATABASE InventoryServiceDB;
GO

USE InventoryServiceDB;
GO

-- Create Products table
CREATE TABLE Products (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- Create StockHistory table
CREATE TABLE StockHistory (
    HistoryId INT PRIMARY KEY IDENTITY(1,1),
    ProductId INT NOT NULL,
    OldQuantity INT NOT NULL,
    NewQuantity INT NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_StockHistory_Products
        FOREIGN KEY (ProductId)
        REFERENCES Products(ProductId)
        ON DELETE CASCADE
);
GO

-- Insert sample products
INSERT INTO Products
    (ProductName, Category, Price, Quantity)
VALUES
    ('Laptop', 'Electronics', 55000.00, 15),
    ('Wireless Mouse', 'Accessories', 799.00, 50),
    ('Keyboard', 'Accessories', 1299.00, 30),
    ('Monitor', 'Electronics', 12500.00, 20),
    ('Office Chair', 'Furniture', 6500.00, 10);
GO

-- Verify inserted data
SELECT * FROM Products;
SELECT * FROM StockHistory;
GO