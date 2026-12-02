/* ============================================================================
   Smart Laundry & Rental Service - demo data (ALL FICTIONAL)
   Run Database/schema.sql first. Each block only inserts if its table is empty,
   so re-running will not create duplicates.

   Demo logins
     Admin    admin_demo     / Admin@123
     Staff    staff_demo     / Staff@123
     Customer customer_demo  / Cust@123
   ============================================================================ */
USE LS;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.admin)
INSERT INTO dbo.admin (Username, Password)
VALUES (N'admin_demo', N'Admin@123');

IF NOT EXISTS (SELECT 1 FROM dbo.staff)
INSERT INTO dbo.staff (Username, Name, Phone, Address, Password, SecurityAnswer)
VALUES (N'staff_demo', N'Demo Staff', N'01000000001', N'1 Demo Street, Dhaka', N'Staff@123', N'blue');

IF NOT EXISTS (SELECT 1 FROM dbo.customer)
INSERT INTO dbo.customer (Username, Name, Phone, Address, Password, SecurityAnswer)
VALUES (N'customer_demo', N'Demo Customer', N'01000000002', N'2 Sample Road, Dhaka', N'Cust@123', N'blue');
GO

/* Rental catalogue. Quantities already account for the Reserved rental below. */
IF NOT EXISTS (SELECT 1 FROM dbo.rental_inventory)
INSERT INTO dbo.rental_inventory (ItemName, Category, Description, AvailableQuantity, PricePerDay, DepositAmount)
VALUES
 (N'Washing Machine', N'Appliance', N'Top-loading, 7 kg',        2, 300.00, 2000.00),
 (N'Clothes Dryer',   N'Appliance', N'Tumble dryer, 6 kg',       2, 250.00, 1500.00),
 (N'Steam Iron',      N'Appliance', N'1800 W steam iron',        5,  50.00,  500.00),
 (N'Ironing Board',   N'Equipment', N'Foldable, adjustable',     4,  40.00,  300.00),
 (N'Drying Rack',     N'Equipment', N'Foldable indoor rack',     6,  30.00,  200.00);
GO

/* Laundry orders - one per interesting status.
   Totals follow the app's pricing: base price + 10 (Dry Wash) + 10 (Iron), times quantity. */
IF NOT EXISTS (SELECT 1 FROM dbo.orders)
INSERT INTO dbo.orders
    (CustomerUsername, Phone, Address, Items, PickupDate, PaymentMethod, TotalPrice, Status, AssignedStaff, TransactionId, PaymentAccount, CreatedAt)
VALUES
 (N'customer_demo', N'01000000002', N'2 Sample Road, Dhaka',
  N'Shirt x2 (Normal Wash + Iron), Jeans x1 (Normal Wash)',
  DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), N'Cash on Delivery', 115.00, N'Pending', NULL, NULL, NULL, DATEADD(HOUR, -3, GETDATE())),

 (N'customer_demo', NULL, NULL,
  N'Bedsheet x1 (Dry Wash), Blanket x1 (Normal Wash)',
  DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), N'Online Payment', 140.00, N'Waiting', NULL, N'TXN000123', N'01000000003', DATEADD(HOUR, -2, GETDATE())),

 (N'customer_demo', N'01000000002', N'2 Sample Road, Dhaka',
  N'T-shirt x3 (Normal Wash)',
  DATEADD(DAY, -5, CAST(GETDATE() AS DATE)), N'Cash on Delivery', 60.00, N'Delivered', N'staff_demo', NULL, NULL, DATEADD(DAY, -7, GETDATE())),

 (N'customer_demo', NULL, NULL,
  N'Pants x2 (Dry Wash + Iron)',
  DATEADD(DAY, -3, CAST(GETDATE() AS DATE)), N'Online Payment', 100.00, N'Delivered', N'staff_demo', N'TXN000124', N'01000000003', DATEADD(DAY, -5, GETDATE()));
GO

/* Rentals: one finished (counts in Finance), one reserved (already deducted from stock above). */
IF NOT EXISTS (SELECT 1 FROM dbo.rentals)
INSERT INTO dbo.rentals
    (CustomerUsername, Phone, Address, ItemName, Quantity, RentalDate, ReturnDate, RentalCost, DepositAmount, Status, AssignedStaff, CreatedAt)
VALUES
 (N'customer_demo', N'01000000002', N'2 Sample Road, Dhaka', N'Steam Iron', 1,
  DATEADD(DAY, -6, CAST(GETDATE() AS DATE)), DATEADD(DAY, -4, CAST(GETDATE() AS DATE)),
  100.00, 500.00, N'Returned', N'staff_demo', DATEADD(DAY, -7, GETDATE())),

 (N'customer_demo', N'01000000002', N'2 Sample Road, Dhaka', N'Washing Machine', 1,
  DATEADD(DAY, 4, CAST(GETDATE() AS DATE)), DATEADD(DAY, 7, CAST(GETDATE() AS DATE)),
  900.00, 2000.00, N'Reserved', NULL, DATEADD(HOUR, -1, GETDATE()));
GO
