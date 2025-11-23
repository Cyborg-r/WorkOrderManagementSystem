using MongoDB.Driver;
using WorkOrderManagementSystem.Models;

namespace WorkOrderManagementSystem.Services;

public class CustomerService
{
    private readonly MongoDbService _mongoDb;

    public CustomerService(MongoDbService mongoDb)
    {
        _mongoDb = mongoDb;
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _mongoDb.Customers.Find(_ => true).SortByDescending(c => c.CreatedAt).ToListAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(string customerId)
    {
        return await _mongoDb.Customers.Find(c => c.Id == customerId).FirstOrDefaultAsync();
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        customer.CreatedAt = DateTime.UtcNow;
        await _mongoDb.Customers.InsertOneAsync(customer);
        return customer;
    }

    public async Task<bool> UpdateCustomerAsync(Customer customer)
    {
        var result = await _mongoDb.Customers.ReplaceOneAsync(c => c.Id == customer.Id, customer);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteCustomerAsync(string customerId)
    {
        var result = await _mongoDb.Customers.DeleteOneAsync(c => c.Id == customerId);
        return result.DeletedCount > 0;
    }

    public async Task<List<Customer>> SearchCustomersAsync(string searchTerm)
    {
        var filter = Builders<Customer>.Filter.Or(
            Builders<Customer>.Filter.Regex(c => c.FirstName, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Customer>.Filter.Regex(c => c.LastName, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Customer>.Filter.Regex(c => c.Email, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Customer>.Filter.Regex(c => c.Phone, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
        );
        
        return await _mongoDb.Customers.Find(filter).ToListAsync();
    }
}


