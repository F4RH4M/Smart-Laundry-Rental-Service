# Smart Laundry & Rental Service

A Windows Forms desktop application for managing a laundry and equipment-rental
business. Customers place laundry orders and rent items, staff process their
assigned jobs, and admins manage everything from one dashboard.

Built as a group project for CSC2210 (Object-Oriented Programming 2), AIUB.

## Features

**Customer**
- Register, log in, and reset a forgotten password with a security answer
- Place laundry orders (item, wash type, optional ironing, quantity, pickup date)
- Pay by Cash on Delivery or online (bKash/Nagad-style transaction details)
- Rent equipment with automatic rental cost and deposit calculation
- View order history and rental history

**Staff**
- See assigned laundry orders and rentals
- Move jobs through their stages (picked up, processing, delivery, returned)

**Admin**
- Verify online payments, assign orders and rentals to staff, decline or cancel
- Filter orders and rentals by status
- Update or delete customer and staff accounts
- Finance dashboard: revenue from delivered orders and returned rentals

## Tech stack
- C# and Windows Forms, .NET Framework 4.7.2
- SQL Server Express via ADO.NET (`System.Data.SqlClient`)
- Visual Studio 2019 or later

## Getting started

### Prerequisites
- Windows
- Visual Studio with the **.NET desktop development** workload
- SQL Server Express, plus SSMS or any SQL client

### 1. Create the database
In SSMS, open and run these in order:
1. `Database/schema.sql` creates the `LS` database and its six tables
2. `Database/seed.sql` adds fictional demo data

Both scripts are safe to re-run.

> **Note:** the scripts were written from the application's queries and were checked
> to run cleanly on SQL Server 2022, but they have not been tested with the app
> itself or compared against the original database. If a column type or name
> doesn't match, please open an issue.

### 2. Point the app at your SQL Server
The connection string is hard-coded in the forms and uses the author's machine
name (`ACER-NITRO-5\SQLEXPRESS`). In Visual Studio press **Ctrl+Shift+H**
(Replace in Files), set the scope to *Entire Solution*, and replace
`ACER-NITRO-5` with `.` (or your own server name). Then
`.\SQLEXPRESS` refers to the SQL Server Express instance on your own computer.

### 3. Run
Open `SmartLaundry.sln` and press **F5**.

## Demo accounts
All data is fictional.

| Role | Username | Password |
|---|---|---|
| Admin | `admin_demo` | `Admin@123` |
| Staff | `staff_demo` | `Staff@123` |
| Customer | `customer_demo` | `Cust@123` |

The seed data also includes sample orders and rentals in several statuses so
every dashboard has something to show.

## Project structure
| Path | Description |
|---|---|
| `SmartLaundry/` | Application source (14 forms) |
| `Database/schema.sql` | Creates the database and tables |
| `Database/seed.sql` | Demo accounts, rental catalogue, sample orders and rentals |

## Known limitations
This is an academic project and is not production-ready:
- Passwords and security answers are stored in plain text (they should be salted and hashed)
- Online payment is simulated: transaction details are recorded but never verified
- The connection string is hard-coded rather than read from `App.config`
- Laundry prices are hard-coded in the code, not stored in the database
- Rental availability is a simple counter and does not account for overlapping dates
- Staff accounts can be edited and deleted in the app but are created directly in the database
