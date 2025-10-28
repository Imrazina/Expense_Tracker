````markdown
#  Expense Tracker

A modern, dark-themed web application built with ASP.NET Core MVC, Entity Framework Core, and PostgreSQL, designed to help users manage and visualize their personal expenses.

The project features a dynamic Expense Dashboard with charts, filtering, and detailed statistics.
````
---

##  Features

-  User registration and login system (session-based authentication)  
-  Add, edit, delete and view expenses  
-  Categorize expenses (food, transport, bills, etc.)  
-  Filter expenses by category and date range  
-  Interactive dashboard with summary cards and a Chart.js line graph  
-  Automatic daily, weekly, and monthly statistics  
-  Persistent data storage using **PostgreSQL + Entity Framework Core**  
-  Responsive interface using **Bootstrap 5**  
-  Full Docker support for easy deployment  

---

##  Technologies Used

| Technology | Purpose |
|-------------|----------|
| **ASP.NET Core MVC** | Application framework |
| **Entity Framework Core** | ORM for database access |
| **PostgreSQL** | Main relational database |
| **Bootstrap 5** | Styling and responsive layout |
| **Chart.js** | Visualization of expense trends |
| **Rider / Visual Studio** | IDE for development |
| **Docker Compose** | Local containerized setup |

---

##  Dashboard Overview

<img width="1317" height="984" alt="Expense Dashboard Screenshot" src="https://github.com/user-attachments/assets/e05d9ae7-323d-43b8-b394-25d9525cce24" />

The **main page** (`Expenses/Index.cshtml`) provides a clean and interactive dashboard for tracking personal spending.

###  Components

| Section | Description |
|----------|-------------|
| **Header** | Page title *Expenses Dashboard* and “Add Expense” button |
| **Filter Form** | Filter expenses by category and date range |
| **Summary Cards** | Displays total expenses for **Today**, **Last 7 Days**, and **This Month** |
| **Chart Section** | Line chart (via Chart.js) showing expenses over time |
| **Actions** | “View All Expenses” button for detailed list view |

###  Visual Style

- Dark gradient background (`#0f0f23 → #1a1a3e`)  
- Neon-accent color scheme (blue `#4e7cfb` + green `#28c76f`)  
- Glass-blur cards with hover animations  
- Fully responsive and optimized for desktop and mobile  

---

##  Installation and Setup

###  Run Locally (via Rider or .NET CLI)

1. Clone the repository:
   ```bash
   git clone https://github.com/Imrazina/Expense_Tracker.git
   cd Expense_Tracker


2. Configure the database connection in `appsettings.json`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Port=5432;Database=expensesdb;Username=anna;Password=secretpassword"
   }
   ```

3. Apply migrations:

   ```bash
   dotnet ef database update
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

---

### 🐳 Run with Docker

1. Build and start containers:

   ```bash
   docker-compose up --build
   ```

2. Access the app in your browser:

   ```
   http://localhost:5000
   ```

---

## 📁 Project Structure

```
ExpenseTracker/
├── Controllers/
│   ├── AccountController.cs       # Handles login & registration
│   └── ExpensesController.cs      # Handles dashboard & expense CRUD
│
├── Data/
│   └── AppDbContext.cs            # EF Core context configuration
│
├── Models/
│   ├── User.cs                    # User entity
│   ├── Expense.cs                 # Expense entity
│   └── Category.cs                # Expense categories
│
├── Views/
│   ├── Account/                   # Auth pages (Login, Register)
│   └── Expenses/                  # Dashboard & CRUD pages
│
├── wwwroot/
│   ├── css/                       # Custom styles
│   └── js/                        # Chart & dashboard scripts
│
├── Program.cs                     # Entry point and middleware setup
├── appsettings.json               # DB configuration
└── ExpenseTracker.csproj
```

---

## 💾 Database Schema

| Table          | Key Columns                                                   | Description          |
| -------------- | ------------------------------------------------------------- | -------------------- |
| **Users**      | `Id`, `Username`, `PasswordHash`, `Email`                     | Registered user data |
| **Categories** | `Id`, `Name`                                                  | Expense categories   |
| **Expenses**   | `Id`, `Description`, `Amount`, `Date`, `CategoryId`, `UserId` | All user expenses    |

---

## 🧭 Application Routes

| Controller             | Route                   | Description            |
| ---------------------- | ----------------------- | ---------------------- |
| **AccountController**  | `/Account/Auth`         | Login & registration   |
| **ExpensesController** | `/Expenses`             | Dashboard (main page)  |
| **ExpensesController** | `/Expenses/Create`      | Add new expense        |
| **ExpensesController** | `/Expenses/Edit/{id}`   | Edit expense           |
| **ExpensesController** | `/Expenses/Delete/{id}` | Delete expense         |
| **ExpensesController** | `/Expenses/All`         | Show all user expenses |
| **HomeController**     | `/`                     | Redirect to dashboard  |

---
