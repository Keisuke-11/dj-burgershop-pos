# DJ's Burger Shop - Staff POS System

A VB.NET WinForms application for the burger shop staff to manage walk-in orders, process payments, view reservations, and track inventory.

## 🛠️ Setup Instructions

### 1. Database Setup
1. Ensure you have **MySQL** or **MariaDB** running (e.g., via XAMPP).
2. Create a new database named `dj_burgershop`.
3. Import the `burger_system_schema.sql` database file.

### 2. Configuration Setup
1. Look in the build output directory (`bin/Debug/net7.0-windows/` or similar) or the root folder.
2. Copy `config.json.example` and rename it to `config.json`.
3. Fill in your MySQL details:
   ```json
   {
     "ServerIP": "localhost",
     "BackupServerIP": "",
     "DatabaseName": "dj_burgershop",
     "Username": "root",
     "Password": "YOUR_PASSWORD_HERE",
     "Port": "3306"
   }
   ```
4. If you run the application, you can also use the **Server Configuration** settings GUI to test and save connection credentials automatically.
