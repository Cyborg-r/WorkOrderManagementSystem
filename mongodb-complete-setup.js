// ============================================
// Complete MongoDB Setup Script
// Work Order Management System
// ============================================
// Copy and paste this ENTIRE script into mongosh
// ============================================

// Switch to or create the database
use WorkOrderManagement;

print("============================================");
print("Setting up Work Order Management Database");
print("============================================");

// Drop existing collections if they exist (optional - remove if you want to keep existing data)
// db.Users.drop();
// db.Customers.drop();
// db.Devices.drop();
// db.WorkOrders.drop();
// db.RepairHistory.drop();

// Create collections explicitly
print("\n1. Creating collections...");
db.createCollection("Users");
db.createCollection("Customers");
db.createCollection("Devices");
db.createCollection("WorkOrders");
db.createCollection("RepairHistory");
print("   ✓ Collections created");

// Create indexes for better performance
print("\n2. Creating indexes...");
db.Users.createIndex({ username: 1 }, { unique: true });
db.Users.createIndex({ email: 1 }, { unique: true });
db.Customers.createIndex({ email: 1 });
db.Customers.createIndex({ phone: 1 });
db.Devices.createIndex({ customerId: 1 });
db.Devices.createIndex({ serialNumber: 1 });
db.WorkOrders.createIndex({ workOrderNumber: 1 }, { unique: true });
db.WorkOrders.createIndex({ customerId: 1 });
db.WorkOrders.createIndex({ deviceId: 1 });
db.WorkOrders.createIndex({ assignedTechnicianId: 1 });
db.WorkOrders.createIndex({ status: 1 });
db.WorkOrders.createIndex({ createdAt: -1 });
db.RepairHistory.createIndex({ workOrderId: 1 });
db.RepairHistory.createIndex({ customerId: 1 });
db.RepairHistory.createIndex({ deviceId: 1 });
db.RepairHistory.createIndex({ technicianId: 1 });
db.RepairHistory.createIndex({ completedAt: -1 });
print("   ✓ Indexes created");

// Create default admin user
// Password: admin123
// BCrypt hash for "admin123" (cost factor 11)
print("\n3. Creating default admin user...");
var adminResult = db.Users.insertOne({
    username: "admin",
    email: "admin@repairshop.com",
    passwordHash: "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy",
    role: "Admin",
    fullName: "System Administrator",
    isActive: true,
    createdAt: new Date()
});

if (adminResult.insertedId) {
    print("   ✓ Admin user created successfully!");
    print("     Username: admin");
    print("     Password: admin123");
} else {
    print("   ✗ Failed to create admin user");
}

// Create sample technician user (optional)
print("\n4. Creating sample technician user...");
var techResult = db.Users.insertOne({
    username: "technician1",
    email: "tech1@repairshop.com",
    passwordHash: "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy", // admin123
    role: "Technician",
    fullName: "John Technician",
    isActive: true,
    createdAt: new Date()
});

if (techResult.insertedId) {
    print("   ✓ Sample technician created!");
    print("     Username: technician1");
    print("     Password: admin123");
}

// Create sample staff user (optional)
print("\n5. Creating sample staff user...");
var staffResult = db.Users.insertOne({
    username: "staff1",
    email: "staff1@repairshop.com",
    passwordHash: "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy", // admin123
    role: "Staff",
    fullName: "Jane Staff",
    isActive: true,
    createdAt: new Date()
});

if (staffResult.insertedId) {
    print("   ✓ Sample staff user created!");
    print("     Username: staff1");
    print("     Password: admin123");
}

// Verify setup
print("\n============================================");
print("Setup Verification");
print("============================================");
print("\nDatabase: WorkOrderManagement");
print("\nCollections:");
db.getCollectionNames().forEach(function(collection) {
    var count = db[collection].countDocuments();
    print("  - " + collection + " (" + count + " documents)");
});

print("\nUsers in database:");
db.Users.find().forEach(function(user) {
    print("  - " + user.username + " (" + user.role + ") - " + (user.isActive ? "Active" : "Inactive"));
});

print("\n============================================");
print("Setup Complete!");
print("============================================");
print("\nDefault Login Credentials:");
print("  Admin:      admin / admin123");
print("  Technician: technician1 / admin123");
print("  Staff:       staff1 / admin123");
print("\nYou can now run the application and log in!");
print("============================================");


