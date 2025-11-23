using MongoDB.Driver;
using WorkOrderManagementSystem.Models;

namespace WorkOrderManagementSystem.Services;

public class RepairHistoryService
{
    private readonly MongoDbService _mongoDb;

    public RepairHistoryService(MongoDbService mongoDb)
    {
        _mongoDb = mongoDb;
    }

    public async Task<List<RepairHistory>> GetAllRepairHistoryAsync()
    {
        return await _mongoDb.RepairHistory.Find(_ => true).SortByDescending(r => r.CompletedAt).ToListAsync();
    }

    public async Task<List<RepairHistory>> GetRepairHistoryByCustomerAsync(string customerId)
    {
        return await _mongoDb.RepairHistory.Find(r => r.CustomerId == customerId).SortByDescending(r => r.CompletedAt).ToListAsync();
    }

    public async Task<List<RepairHistory>> GetRepairHistoryByDeviceAsync(string deviceId)
    {
        return await _mongoDb.RepairHistory.Find(r => r.DeviceId == deviceId).SortByDescending(r => r.CompletedAt).ToListAsync();
    }

    public async Task<List<RepairHistory>> GetRepairHistoryByTechnicianAsync(string technicianId)
    {
        return await _mongoDb.RepairHistory.Find(r => r.TechnicianId == technicianId).SortByDescending(r => r.CompletedAt).ToListAsync();
    }

    public async Task<List<RepairHistory>> GetRepairHistoryByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var filter = Builders<RepairHistory>.Filter.And(
            Builders<RepairHistory>.Filter.Gte(r => r.CompletedAt, startDate),
            Builders<RepairHistory>.Filter.Lte(r => r.CompletedAt, endDate)
        );
        
        return await _mongoDb.RepairHistory.Find(filter).SortByDescending(r => r.CompletedAt).ToListAsync();
    }

    public async Task<RepairHistory?> GetRepairHistoryByIdAsync(string historyId)
    {
        return await _mongoDb.RepairHistory.Find(r => r.Id == historyId).FirstOrDefaultAsync();
    }
}


