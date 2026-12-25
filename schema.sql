-- Sample database for the WorkOrders console app.
-- Run this in SQL Server Management Studio or sqlcmd against a local instance.

IF DB_ID(N'PracticeDb') IS NULL
    CREATE DATABASE PracticeDb;
GO

USE PracticeDb;
GO

IF OBJECT_ID(N'dbo.WorkOrderServices', N'U') IS NOT NULL DROP TABLE dbo.WorkOrderServices;
IF OBJECT_ID(N'dbo.WorkOrders', N'U') IS NOT NULL DROP TABLE dbo.WorkOrders;
IF OBJECT_ID(N'dbo.ServiceType', N'U') IS NOT NULL DROP TABLE dbo.ServiceType;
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

CREATE TABLE dbo.ServiceType
(
    ServiceCode char(3)      NOT NULL PRIMARY KEY,
    TypeName    varchar(50)  NOT NULL UNIQUE
);

CREATE TABLE dbo.WorkOrderServices
(
    WorkOrderID   int            NOT NULL,
    ServiceCode   char(3)        NOT NULL,
    ServiceAmount numeric(18, 5) NOT NULL,
    CONSTRAINT PK_WorkOrderServices PRIMARY KEY (WorkOrderID, ServiceCode),
    CONSTRAINT FK_WorkOrderServices_WorkOrders
        FOREIGN KEY (WorkOrderID) REFERENCES dbo.WorkOrders (WorkOrderID),
    CONSTRAINT FK_WorkOrderServices_ServiceType
        FOREIGN KEY (ServiceCode) REFERENCES dbo.ServiceType (ServiceCode)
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
    (5, N'1005', 'Acme Parts',          3,  90.00000),
    (6, N'1006', 'Europass',            1,   0.00000);

INSERT INTO dbo.WorkOrders (WorkOrderID, CustomerID, Status, DueDate, Description, WorkOrderAmount) VALUES
    (2001, 1, 'Open',        '2026-12-05', 'Replace hydraulic seal', 875.37500),
    (2002, 1, 'Batched',     '2026-12-18', 'Calibrate press',        840.12500),
    (2003, 2, 'Closed',      '2026-11-20', 'Inspect conveyor',       545.50000),
    (2004, 2, 'Open',        '2026-12-22', 'Rewire control panel',   960.06550),
    (2005, 5, 'Completed',   '2026-12-15', 'Replace compressor',     780.00000),
    (2006, 3, 'Open',        '2026-12-20', 'Restore service after payment', 720.00000),
    (2007, 6, 'Open',        '2026-12-16', 'Inspect loading dock',          675.25000);

INSERT INTO dbo.ServiceType (ServiceCode, TypeName) VALUES
    ('RET', 'Return'),
    ('DEL', 'Delivery'),
    ('EXC', 'Exchange'),
    ('WAR', 'Warranty'),
    ('INS', 'Installation'),
    ('REP', 'Repair'),
    ('INP', 'Inspection');

-- Northwind (account 1001) is the one customer with a single service per work order.
-- Contoso (Inactive, account 1002) includes Return. Other work orders have at least
-- two services. Amounts still add up to WorkOrderAmount.
INSERT INTO dbo.WorkOrderServices (WorkOrderID, ServiceCode, ServiceAmount) VALUES
    (2001, 'DEL', 875.37500),
    (2002, 'REP', 840.12500),
    (2003, 'RET',  95.25000),
    (2003, 'DEL', 290.00000),
    (2003, 'EXC', 160.25000),
    (2004, 'RET', 175.00000),
    (2004, 'DEL', 515.06550),
    (2004, 'WAR', 270.00000),
    (2005, 'DEL', 410.00000),
    (2005, 'INP', 370.00000),
    (2006, 'RET', 120.50000),
    (2006, 'DEL', 389.50000),
    (2006, 'EXC', 210.00000),
    (2007, 'DEL', 365.25000),
    (2007, 'INS', 310.00000);
GO
