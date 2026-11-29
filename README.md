# Auto Service — WPF Work Order Management Application

A desktop application for an auto repair shop: customers register, browse the service catalog and create repair work orders for their vehicles, while managers and administrators manage all orders, updating their status, assigned technician and selected services. The application is written in C# (WPF, .NET Framework 4.8) and uses the MS SQL Server database `AutoServiceDB`, developed in Lab 3.

## Visual demonstration

Sign-in screen:

![Sign in](docs/screenshots/login.png)

Registration with field validation:

![Registration](docs/screenshots/register.png)

Service catalog (template-based display, search, filtering and sorting):

![Service catalog](docs/screenshots/services.png)

Creating a work order:

![Create order](docs/screenshots/order-create.png)

Order management (administrator):

![Orders](docs/screenshots/orders.png)

Users and roles:

![Users](docs/screenshots/users.png)

## Installation

Requirements: Windows 10/11, Visual Studio 2022 with the .NET desktop development workload, .NET Framework 4.8, MS SQL Server (Express or LocalDB), and SQL Server Management Studio.

1. Clone the repository:
   ```bash
   git clone https://github.com/oniban141/AutoServiceWPF.git
   cd AutoServiceWPF
   ```
2. Create the database: run the following scripts in SSMS in order:
   ```text
   Database/01_CreateAutoServiceDB.sql   — tables and sample data
   Database/02_UsersAndRoles.sql         — roles and user accounts
   ```
3. Specify your server in the connection string in `AutoServiceApp/App.config`:
   ```xml
   <add name="AutoServiceDB"
        connectionString="Data Source=.;Initial Catalog=AutoServiceDB;Integrated Security=True" />
   ```
   For SQL Express: `Data Source=.\SQLEXPRESS`, for LocalDB: `Data Source=(localdb)\MSSQLLocalDB`.
4. Open `AutoServiceWPF.sln` in Visual Studio and run the project (F5).

## Usage

The sign-in window opens at startup. You can sign in, register as a customer or continue as a guest.

Test accounts:

| Username | Password | Role |
|----------|----------|------|
| `admin` | `admin123` | Administrator |
| `manager` | `manager123` | Manager |
| `ivanov` | `client123` | Customer (I. I. Ivanov) |

Role-based access permissions:

| Feature | Guest | Customer | Manager | Administrator |
|---------|:-----:|:--------:|:-------:|:-------------:|
| Service catalog (search, filtering, sorting) | + | + | + | + |
| Registration and sign-in | + | – | – | – |
| Create an order | – | Own vehicles | Any customer | Any customer |
| View orders | – | Own orders only | All | All |
| Cancel an open order | – | + | – | – |
| Edit an order (status, technician, services) | – | – | + | + |
| Delete an order | – | – | – | + |
| Manage users and roles | – | – | – | + |

Typical customer workflow: Registration → sign in → Service catalog → Create order → select a vehicle (or add one using the + button), technician, date and services → Save → the order appears in the Orders section.

All form fields are validated: username format, password length and composition, phone number `+7XXXXXXXXXX`, email, license plate `A123BC77`, 17-character VIN, year of manufacture, service quantity from 1 to 100, and a scheduled date no earlier than the order date. Database connection and constraint errors are caught and displayed with a clear message; unhandled exceptions are caught by `App.DispatcherUnhandledException`.

## Project structure

```text
AutoServiceWPF/
├── AutoServiceWPF.sln
├── Database/
│   ├── 01_CreateAutoServiceDB.sql   # database schema and sample data (Lab 3)
│   └── 02_UsersAndRoles.sql         # Roles and Users tables
└── AutoServiceApp/
    ├── App.xaml(.cs)                # styles and global error handling
    ├── App.config                   # database connection string
    ├── MainWindow.xaml(.cs)         # main window: menu and Frame for pages
    ├── Models/                      # User, Role, Service, Car, Client, Master, Order, OrderItem
    ├── Data/                        # Db, UserRepository, CatalogRepository, OrderRepository
    ├── Services/                    # Session (roles), Navigator, Validator, PasswordHasher
    ├── Pages/                       # Login, Register, Services, Orders, OrderEdit, Users
    └── Dialogs/                     # AddCarWindow — adding a vehicle
```

## Data

The application uses the `AutoServiceDB` database (MS SQL Server), normalized to third normal form (3NF):

| Table | Purpose |
|-------|---------|
| `ClientTypes`, `Clients` | Customers and their types |
| `Cars` | Customer vehicles |
| `Masters` | Technicians and their specializations |
| `ServiceCategories`, `Services` | Service catalog with prices and durations |
| `Parts` | Spare parts in stock |
| `WorkOrders` | Work orders: dates, vehicle, technician, status and total |
| `OrderServices`, `OrderParts` | Services and parts included in an order (many-to-many relationship) |
| `Payments` | Order payments |
| `Roles`, `Users` | Application roles and user accounts |

Passwords are stored as SHA-256 hashes. All queries are parameterized (`SqlParameter`), and order updates are performed within transactions.

## License

The project is distributed under the MIT license — see the [LICENSE](LICENSE) file.
