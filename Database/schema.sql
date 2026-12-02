/* ============================================================================
   Smart Laundry & Rental Service - database schema
   Target : SQL Server Express (database name must stay "LS": the app expects it)
   Usage  : run this file first, then Database/seed.sql
   Safe to re-run: existing database and tables are left untouched.
   ============================================================================ */

IF DB_ID(N'LS') IS NULL
    CREATE DATABASE LS;
GO

USE LS;
GO

/* ---------------------------------------------------------------------------
   Users: one table per role. Login checks admin, then staff, then customer.
   NOTE: passwords and security answers are plain text (academic project).
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.admin', N'U') IS NULL
CREATE TABLE dbo.admin (
    Username NVARCHAR(50)  NOT NULL PRIMARY KEY,
    Password NVARCHAR(100) NOT NULL
);
GO

IF OBJECT_ID(N'dbo.staff', N'U') IS NULL
CREATE TABLE dbo.staff (
    Username       NVARCHAR(50)  NOT NULL PRIMARY KEY,
    Name           NVARCHAR(100) NOT NULL,
    Phone          NVARCHAR(20)  NOT NULL,
    Address        NVARCHAR(255) NOT NULL,
    Password       NVARCHAR(100) NOT NULL,
    SecurityAnswer NVARCHAR(100) NOT NULL
);
GO

IF OBJECT_ID(N'dbo.customer', N'U') IS NULL
CREATE TABLE dbo.customer (
    Username       NVARCHAR(50)  NOT NULL PRIMARY KEY,
    Name           NVARCHAR(100) NOT NULL,
    Phone          NVARCHAR(20)  NOT NULL,
    Address        NVARCHAR(255) NOT NULL,
    Password       NVARCHAR(100) NOT NULL,
    SecurityAnswer NVARCHAR(100) NOT NULL
);
GO

/* ---------------------------------------------------------------------------
   Laundry orders
   Status flow used by the app:
     Waiting (online payment awaiting admin verification) / Pending (cash)
       -> Assigned -> Picked Up -> Processing -> Completed -> In Delivery
       -> Payment Collected (cash only) -> Delivered
     or Declined (admin)
   Items is a single text line, e.g. 'Shirt x2 (Normal Wash + Iron), Jeans x1 (Normal Wash)'
   Phone/Address are NULL for online-payment orders (that screen doesn't save them).
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.orders', N'U') IS NULL
CREATE TABLE dbo.orders (
    OrderId          INT IDENTITY(1,1) PRIMARY KEY,
    CustomerUsername NVARCHAR(50)   NOT NULL,
    Phone            NVARCHAR(20)   NULL,
    Address          NVARCHAR(255)  NULL,
    Items            NVARCHAR(MAX)  NOT NULL,
    PickupDate       DATE           NOT NULL,
    PaymentMethod    NVARCHAR(30)   NOT NULL,   -- 'Cash on Delivery' | 'Online Payment'
    TotalPrice       DECIMAL(10,2)  NOT NULL,
    Status           NVARCHAR(30)   NOT NULL,
    AssignedStaff    NVARCHAR(50)   NULL,
    TransactionId    NVARCHAR(50)   NULL,       -- online payments only
    PaymentAccount   NVARCHAR(20)   NULL,       -- online payments only (11-digit number)
    CreatedAt        DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

/* ---------------------------------------------------------------------------
   Rental catalogue and rentals
   Rental status flow: Reserved -> Assigned -> Out for Delivery -> Rented
                       -> Returned, or Cancelled
   AvailableQuantity goes down by 1 when an item is reserved and back up
   on return/cancel.
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.rental_inventory', N'U') IS NULL
CREATE TABLE dbo.rental_inventory (
    ItemId            INT IDENTITY(1,1) PRIMARY KEY,
    ItemName          NVARCHAR(100)  NOT NULL,
    Category          NVARCHAR(50)   NOT NULL,
    Description       NVARCHAR(255)  NULL,
    AvailableQuantity INT            NOT NULL,
    PricePerDay       DECIMAL(10,2)  NOT NULL,
    DepositAmount     DECIMAL(10,2)  NOT NULL
);
GO

IF OBJECT_ID(N'dbo.rentals', N'U') IS NULL
CREATE TABLE dbo.rentals (
    RentalId         INT IDENTITY(1,1) PRIMARY KEY,
    CustomerUsername NVARCHAR(50)   NOT NULL,
    Phone            NVARCHAR(20)   NOT NULL,
    Address          NVARCHAR(255)  NOT NULL,
    ItemName         NVARCHAR(100)  NOT NULL,
    Quantity         INT            NOT NULL DEFAULT 1,
    RentalDate       DATE           NOT NULL,
    ReturnDate       DATE           NOT NULL,
    RentalCost       DECIMAL(10,2)  NOT NULL,
    DepositAmount    DECIMAL(10,2)  NOT NULL,
    Status           NVARCHAR(30)   NOT NULL,
    AssignedStaff    NVARCHAR(50)   NULL,
    CreatedAt        DATETIME       NOT NULL DEFAULT GETDATE()
);
GO
