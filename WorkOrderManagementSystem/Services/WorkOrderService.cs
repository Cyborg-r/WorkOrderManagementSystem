using MongoDB.Driver;
using WorkOrderManagementSystem.Models;

namespace WorkOrderManagementSystem.Services;

public class WorkOrderService
{
    private readonly MongoDbService _mongoDb;

    public WorkOrderService(MongoDbService mongoDb)
    {
        _mongoDb = mongoDb;
    }

    public async Task<List<WorkOrder>> GetAllWorkOrdersAsync()
    {
        return await _mongoDb.WorkOrders.Find(_ => true).SortByDescending(w => w.CreatedAt).ToListAsync();
    }

    public async Task<List<WorkOrder>> GetWorkOrdersByStatusAsync(string status)
    {
        return await _mongoDb.WorkOrders.Find(w => w.Status == status).SortByDescending(w => w.CreatedAt).ToListAsync();
    }

    public async Task<List<WorkOrder>> GetWorkOrdersByTechnicianAsync(string technicianId)
    {
        return await _mongoDb.WorkOrders.Find(w => w.AssignedTechnicianId == technicianId).SortByDescending(w => w.CreatedAt).ToListAsync();
    }

    public async Task<List<WorkOrder>> GetWorkOrdersByCustomerAsync(string customerId)
    {
        return await _mongoDb.WorkOrders.Find(w => w.CustomerId == customerId).SortByDescending(w => w.CreatedAt).ToListAsync();
    }

    public async Task<WorkOrder?> GetWorkOrderByIdAsync(string workOrderId)
    {
        return await _mongoDb.WorkOrders.Find(w => w.Id == workOrderId).FirstOrDefaultAsync();
    }

    public async Task<WorkOrder> CreateWorkOrderAsync(WorkOrder workOrder)
    {
        workOrder.WorkOrderNumber = await GenerateWorkOrderNumberAsync();
        workOrder.CreatedAt = DateTime.UtcNow;
        workOrder.UpdatedAt = DateTime.UtcNow;
        workOrder.Status = "Pending";
        CalculateTotalCost(workOrder);
        
        await _mongoDb.WorkOrders.InsertOneAsync(workOrder);
        return workOrder;
    }

    public async Task<bool> UpdateWorkOrderAsync(WorkOrder workOrder)
    {
        workOrder.UpdatedAt = DateTime.UtcNow;
        
        if (workOrder.Status == "Completed" && workOrder.CompletedAt == null)
        {
            workOrder.CompletedAt = DateTime.UtcNow;
            
            // Move to repair history
            var history = new RepairHistory
            {
                WorkOrderId = workOrder.Id,
                WorkOrderNumber = workOrder.WorkOrderNumber,
                CustomerId = workOrder.CustomerId,
                DeviceId = workOrder.DeviceId,
                Diagnosis = workOrder.Diagnosis,
                PartsUsed = workOrder.PartsUsed,
                LaborCost = workOrder.LaborCost,
                TotalCost = workOrder.TotalCost,
                TechnicianId = workOrder.AssignedTechnicianId,
                TechnicianNotes = workOrder.TechnicianNotes,
                CompletedAt = workOrder.CompletedAt.Value
            };
            
            await _mongoDb.RepairHistory.InsertOneAsync(history);
        }
        
        CalculateTotalCost(workOrder);
        var result = await _mongoDb.WorkOrders.ReplaceOneAsync(w => w.Id == workOrder.Id, workOrder);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteWorkOrderAsync(string workOrderId)
    {
        var result = await _mongoDb.WorkOrders.DeleteOneAsync(w => w.Id == workOrderId);
        return result.DeletedCount > 0;
    }

    private void CalculateTotalCost(WorkOrder workOrder)
    {
        var partsTotal = workOrder.PartsUsed.Sum(p => p.TotalPrice);
        workOrder.TotalCost = workOrder.LaborCost + partsTotal;
    }

    private async Task<string> GenerateWorkOrderNumberAsync()
    {
        var year = DateTime.Now.Year;
        var month = DateTime.Now.Month.ToString("D2");
        
        var filter = Builders<WorkOrder>.Filter.And(
            Builders<WorkOrder>.Filter.Gte(w => w.CreatedAt, new DateTime(year, DateTime.Now.Month, 1)),
            Builders<WorkOrder>.Filter.Lt(w => w.CreatedAt, new DateTime(year, DateTime.Now.Month, 1).AddMonths(1))
        );
        
        var count = await _mongoDb.WorkOrders.CountDocumentsAsync(filter);
        var sequence = (count + 1).ToString("D4");
        
        return $"WO-{year}{month}-{sequence}";
    }

    public async Task<List<WorkOrder>> SearchWorkOrdersAsync(string searchTerm)
    {
        var filter = Builders<WorkOrder>.Filter.Regex(
            w => w.WorkOrderNumber,
            new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")
        );
        
        return await _mongoDb.WorkOrders.Find(filter).ToListAsync();
    }
}


