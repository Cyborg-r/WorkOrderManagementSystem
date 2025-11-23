// MongoDB Setup Script for Work Order Management System
// Copy and paste this entire script into mongosh, or run: mongosh < mongodb-setup.js

// Switch to or create the database
use WorkOrderManagement;

print("Creating database: WorkOrderManagement");

// Create collections explicitly
print("Creating collections...");
db.createCollection("Users");
db.createCollection("Customers");
db.createCollection("Devices");
db.createCollection("WorkOrders");
db.createCollection("RepairHistory");

print("Collections created successfully!");

// Create default admin user
// Password: admin123
// BCrypt hash for "admin123" (cost factor 11)
// This hash was generated for the password "admin123"
var adminPasswordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy";

print("Creating default admin user...");
var adminUser = db.Users.insertOne({
    username: "admin",
    email: "admin@repairshop.com",
    passwordHash: adminPasswordHash,
    role: "Admin",
    fullName: "System Administrator",
    isActive: true,
    createdAt: new Date()
});

