using MongoDB.Driver;
using WorkOrderManagementSystem.Models;

namespace WorkOrderManagementSystem.Services;

public class DeviceService
{
    private readonly MongoDbService _mongoDb;

    public DeviceService(MongoDbService mongoDb)
    {
        _mongoDb = mongoDb;
    }

    public async Task<List<Device>> GetAllDevicesAsync()
    {
        return await _mongoDb.Devices.Find(_ => true).SortByDescending(d => d.CreatedAt).ToListAsync();
    }

    public async Task<List<Device>> GetDevicesByCustomerIdAsync(string customerId)
    {
        return await _mongoDb.Devices.Find(d => d.CustomerId == customerId).ToListAsync();
    }

    public async Task<Device?> GetDeviceByIdAsync(string deviceId)
    {
        return await _mongoDb.Devices.Find(d => d.Id == deviceId).FirstOrDefaultAsync();
    }

    public async Task<Device> CreateDeviceAsync(Device device)
    {
        device.CreatedAt = DateTime.UtcNow;
        await _mongoDb.Devices.InsertOneAsync(device);
        return device;
    }

    public async Task<bool> UpdateDeviceAsync(Device device)
    {
        var result = await _mongoDb.Devices.ReplaceOneAsync(d => d.Id == device.Id, device);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteDeviceAsync(string deviceId)
    {
        var result = await _mongoDb.Devices.DeleteOneAsync(d => d.Id == deviceId);
        return result.DeletedCount > 0;
    }

    public async Task<List<Device>> SearchDevicesAsync(string searchTerm)
    {
        var filter = Builders<Device>.Filter.Or(
            Builders<Device>.Filter.Regex(d => d.Brand, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Device>.Filter.Regex(d => d.Model, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Device>.Filter.Regex(d => d.SerialNumber, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Device>.Filter.Regex(d => d.DeviceType, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
        );
        
        return await _mongoDb.Devices.Find(filter).ToListAsync();
    }
}


