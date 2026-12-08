BUS TICKET MANAGEMENT SYSTEM - WINDOWS FORMS

FORMS INCLUDED
1. WelcomeForm - first screen
2. AdminLoginForm and AdminForm
3. ManagerLoginForm and ManagerForm
4. CustomerLoginForm, CustomerSignupForm and CustomerForm

HOW TO OPEN
1. Extract the ZIP.
2. Open Bus Management System.slnx in Visual Studio.
3. In SQL Server Management Studio, open and execute DATABASE/BusTicketDB.sql.
4. Open Program.cs and update the SQL Server instance name in the connection string.
5. Press F5.

LOGIN
Admin: admin / admin1234
Manager: manager / manager1234
Customer: create an account from Customer Login.

DESIGNER
Each screen has its own .cs and .Designer.cs file. In Solution Explorer, right-click a Form .cs file and choose View Designer. Controls are normal Windows Forms controls. You can move/add controls using Toolbox and Properties.

NOTE
The project reuses the existing MODEL, BUSINESS and REPOSITORY classes and SQL database. The Windows Forms build was not executed in this environment; build it in Visual Studio on Windows and share any error if one appears.
