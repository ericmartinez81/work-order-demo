-- Sample database for the WorkOrders console app.
-- Run this in SQL Server Management Studio or sqlcmd against a local instance.

IF DB_ID(N'PracticeDb') IS NULL
    CREATE DATABASE PracticeDb;
GO

USE PracticeDb;
GO

IF OBJECT_ID(N'dbo.WorkOrders', N'U') IS NOT NULL DROP TABLE dbo.WorkOrders;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID(N'dbo.CustomerStatus', N'U') IS NOT NULL DROP TABLE dbo.CustomerStatus;
GO

CREATE TABLE dbo.CustomerStatus
(
    CustomerStatusID int         NOT NULL PRIMARY KEY,
    StatusName       varchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.Customers
(
    CustomerID       int            NOT NULL PRIMARY KEY,
    AccountNumber    nvarchar(50)   NOT NULL,
    CustomerName     varchar(100)   NULL,
    CustomerStatusID int            NOT NULL,
    -- Past-due balance drives the open work-order flag. Status is used only
    -- for the reason text when the customer is Suspended Non-Pay.
    PastDueBalance   numeric(18, 5) NOT NULL
        CONSTRAINT DF_Customers_PastDueBalance DEFAULT (0),
    CONSTRAINT FK_Customers_CustomerStatus
        FOREIGN KEY (CustomerStatusID) REFERENCES dbo.CustomerStatus (CustomerStatusID)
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

INSERT INTO dbo.CustomerStatus (CustomerStatusID, StatusName) VALUES
    (1, 'Active'),
    (2, 'Inactive'),
    (3, 'Suspended Non-Pay');

INSERT INTO dbo.Customers (CustomerID, AccountNumber, CustomerName, CustomerStatusID, PastDueBalance) VALUES
    (1, N'1001', 'Northwind Tools',     1, 250.00000),
    (2, N'1002', 'Contoso Fabrication', 2,   0.00000),
    (3, N'1003', 'Harbor Maintenance',  3, 180.50000),
    (4, N'1004', NULL,                  3,   0.00000),
    (6, N'1006', 'Europass',            1,   0.00000);

INSERT INTO dbo.WorkOrders (WorkOrderID, CustomerID, Status, DueDate, Description, WorkOrderAmount) VALUES
    (1001, 1, 'Open',        '2026-12-05', 'Replace hydraulic seal', 1250.37500),
    (1002, 1, 'In Progress', '2026-12-18', 'Calibrate press',        840.12500),
    (1003, 2, 'Closed',      '2026-11-20', 'Inspect conveyor',       495.50000),
    (1004, 2, 'Open',        '2026-12-22', 'Rewire control panel',   2175.06250),
    (1006, 3, 'Open',        '2026-12-20', 'Restore service after payment', 320.00000),
    (1007, 6, 'Open',        '2026-12-16', 'Inspect loading dock',          675.25000);
GO
