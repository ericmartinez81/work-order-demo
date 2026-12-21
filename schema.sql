-- Sample database for the WorkOrders console app.
-- Run this in SQL Server Management Studio or sqlcmd against a local instance.

IF DB_ID(N'PracticeDb') IS NULL
    CREATE DATABASE PracticeDb;
GO

USE PracticeDb;
GO

IF OBJECT_ID(N'dbo.WorkOrders', N'U') IS NOT NULL DROP TABLE dbo.WorkOrders;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
GO

CREATE TABLE dbo.Customers
(
    CustomerID   int          NOT NULL PRIMARY KEY,
    CustomerName varchar(100) NULL
);

CREATE TABLE dbo.WorkOrders
(
    WorkOrderID     int            NOT NULL PRIMARY KEY,
    CustomerID      int            NOT NULL,
    Status          varchar(50)    NOT NULL,
    DueDate         datetime       NOT NULL,
    Description     varchar(200)   NOT NULL,
    -- 5 decimal places of precision are required for specific districts and
    -- states that require higher rate precision than the standard 2 decimals.
    WorkOrderAmount numeric(18, 5) NOT NULL,
    CONSTRAINT FK_WorkOrders_Customers
        FOREIGN KEY (CustomerID) REFERENCES dbo.Customers (CustomerID)
);
GO

INSERT INTO dbo.Customers (CustomerID, CustomerName) VALUES
    (1, 'Northwind Tools'),
    (2, 'Contoso Fabrication'),
    (3, 'Harbor Maintenance'),
    (4, NULL);

INSERT INTO dbo.WorkOrders (WorkOrderID, CustomerID, Status, DueDate, Description, WorkOrderAmount) VALUES
    (1001, 1, 'Open',        '2026-12-05', 'Replace hydraulic seal', 1250.37500),
    (1002, 1, 'In Progress', '2026-12-18', 'Calibrate press',        840.12500),
    (1003, 2, 'Closed',      '2026-11-20', 'Inspect conveyor',       495.50000),
    (1004, 2, 'Open',        '2026-12-22', 'Rewire control panel',   2175.06250);
GO
