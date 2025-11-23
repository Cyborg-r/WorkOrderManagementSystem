# MongoDB Setup Instructions

## Quick Setup (Copy & Paste)

Copy and paste the following commands directly into `mongosh`:

```javascript
// Switch to or create the database
use WorkOrderManagement;

// Create collections
db.createCollection("Users");
db.createCollection("Customers");
db.createCollection("Devices");
db.createCollection("WorkOrders");
db.createCollection("RepairHistory");

// Create default admin user (Password: admin123)
// BCrypt hash for "admin123"
db.Users.insertOne({
    username: "admin",
    email: "admin@repairshop.com",
    passwordHash: "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy",
    role: "Admin",
    fullName: "System Administrator",
    isActive: true,
    createdAt: new Date()
});

// Verify setup
print("Database: WorkOrderManagement");
print("Collections:");
db.getCollectionNames().forEach(function(c) { print("  - " + c); });
print("\nAdmin user created!");
print("Login credentials: admin / admin123");
```

## Alternative: Run from File

1. Save the `mongodb-setup.js` file
2. Run: `mongosh < mongodb-setup.js`

## Verify Setup

After running the script, verify with:

```javascript
use WorkOrderManagement;
show collections;
db.Users.find().pretty();
```

## Default Login Credentials

- **Username:** admin
- **Password:** admin123

## Note

The application will also automatically create the admin user on first run if it doesn't exist, but running this script ensures everything is set up correctly from the start.


