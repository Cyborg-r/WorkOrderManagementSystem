using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WorkOrderManagementSystem.Models;

namespace WorkOrderManagementSystem.Services;

public class MongoDbService
{
    private readonly IMongoDatabase _database;

    public MongoDbService(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
    public IMongoCollection<Customer> Customers => _database.GetCollection<Customer>("Customers");
    public IMongoCollection<Device> Devices => _database.GetCollection<Device>("Devices");
    public IMongoCollection<WorkOrder> WorkOrders => _database.GetCollection<WorkOrder>("WorkOrders");
    public IMongoCollection<RepairHistory> RepairHistory => _database.GetCollection<RepairHistory>("RepairHistory");
}


