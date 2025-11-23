# Work Order Management System

A comprehensive Blazor Server application for managing work orders in electronics repair shops, built with C# and MongoDB.

## Features

- **User Authentication & Role Management**
  - Secure login system with role-based access control
  - Roles: Admin, Technician, Staff
  - Default admin credentials: `admin` / `admin123`

- **Customer Management**
  - Add, edit, and delete customers
  - Search functionality
  - Customer contact information management

- **Device Management**
  - Track device information (type, brand, model, serial number)
  - Link devices to customers
  - Device history tracking

- **Work Order Management**
  - Create and track repair jobs
  - Status tracking (Pending, In Progress, Completed, Cancelled)
  - Automatic work order number generation
  - Parts and labor cost tracking
  - Technician assignment

- **Repair History**
  - Complete history of all completed repairs
  - Search by date range
  - Detailed repair information

- **Analytics & Reports**
  - Technician performance reports
  - Job type analysis
  - Revenue reports
  - Dashboard with key metrics

- **User Management (Admin Only)**
  - Create and manage user accounts
  - Role assignment
  - User activation/deactivation

## Prerequisites

- .NET 8.0 SDK
- MongoDB (local installation or MongoDB Atlas)
- Visual Studio 2022 or VS Code

## Installation

1. **Install MongoDB**
   - Download and install MongoDB from [mongodb.com](https://www.mongodb.com/try/download/community)
   - Or use MongoDB Atlas for cloud hosting

2. **Configure MongoDB Connection**
   - Update `appsettings.json` with your MongoDB connection string:
   ```json
   "MongoDbSettings": {
     "ConnectionString": "mongodb://localhost:27017",
     "DatabaseName": "WorkOrderManagement"
   }
   ```

3. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Access the Application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`
   - Login with default admin credentials: `admin` / `admin123`

## Project Structure

```
WorkOrderManagementSystem/
├── Components/
│   ├── Layout/          # Layout components (MainLayout, NavMenu)
│   ├── Pages/           # Blazor pages (Login, Dashboard, Customers, etc.)
│   └── _Imports.razor   # Global imports
├── Models/              # Data models (User, Customer, Device, WorkOrder, etc.)
│   └── DTOs/            # Data Transfer Objects
├── Services/            # Business logic services
│   ├── MongoDbService.cs
│   ├── AuthService.cs
│   ├── CustomerService.cs
│   ├── DeviceService.cs
│   ├── WorkOrderService.cs
│   ├── RepairHistoryService.cs
│   ├── ReportService.cs
│   └── CustomAuthStateProvider.cs
├── Program.cs           # Application entry point and service configuration
└── appsettings.json    # Configuration file
```

## Usage Guide

### Initial Setup

1. **Login**: Use the default admin account (`admin` / `admin123`)
2. **Create Users**: Navigate to User Management and create accounts for technicians and staff
3. **Add Customers**: Start by adding customers through the Customers page
4. **Add Devices**: When creating a work order, you can select a customer and their devices

### Creating a Work Order

1. Navigate to **Work Orders**
2. Click **Create Work Order**
3. Select a customer (devices will load automatically)
4. Select the device to repair
5. Enter diagnosis and assign a technician
6. Add parts used with quantities and prices
7. Set labor cost
8. Save the work order

### Managing Work Orders

- **Update Status**: Edit a work order to change its status
- **Complete Order**: When status is set to "Completed", the order is automatically moved to Repair History
- **Track Progress**: View all work orders with their current status

### Reports & Analytics

- **Technician Reports**: View performance metrics for each technician
- **Job Type Reports**: Analyze repairs by device type
- **Revenue Reports**: Track revenue by date range
- **Dashboard**: Quick overview of key metrics

## Database Collections

The system uses the following MongoDB collections:
- `Users` - User accounts and authentication
- `Customers` - Customer information
- `Devices` - Device details linked to customers
- `WorkOrders` - Active repair jobs
- `RepairHistory` - Completed repair records

## Security Features

- Password hashing using BCrypt
- Session-based authentication
- Role-based authorization
- Protected routes based on user roles

## Development

### Adding New Features

1. Create models in `Models/` directory
2. Add services in `Services/` directory
3. Create Blazor pages in `Components/Pages/`
4. Register services in `Program.cs`
5. Update navigation in `NavMenu.razor` if needed

### Testing

Run the application in development mode:
```bash
dotnet run --environment Development
```

## Troubleshooting

### MongoDB Connection Issues
- Ensure MongoDB is running
- Check connection string in `appsettings.json`
- Verify MongoDB port (default: 27017)

### Authentication Issues
- Clear browser cookies/session storage
- Verify default admin user was created (check MongoDB)
- Check authentication state provider configuration

### Build Errors
- Run `dotnet restore` to restore packages
- Ensure .NET 8.0 SDK is installed
- Check for missing using statements

## License

This project is created for educational purposes.

## Support

For issues or questions, please check the code comments or MongoDB documentation.


