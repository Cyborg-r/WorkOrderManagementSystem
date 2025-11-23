using MongoDB.Driver;
using WorkOrderManagementSystem.Models;
using WorkOrderManagementSystem.Models.DTOs;

namespace WorkOrderManagementSystem.Services;

public class ReportService
{
    private readonly MongoDbService _mongoDb;
    private readonly AuthService _authService;

    public ReportService(MongoDbService mongoDb, AuthService authService)
    {
        _mongoDb = mongoDb;
        _authService = authService;
    }

    public async Task<List<ReportDto>> GetTechnicianReportsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var technicians = await _mongoDb.Users.Find(u => u.Role == "Technician" && u.IsActive).ToListAsync();
        var reports = new List<ReportDto>();

        foreach (var technician in technicians)
        {
            var filter = Builders<RepairHistory>.Filter.Eq(r => r.TechnicianId, technician.Id);
            
            if (startDate.HasValue && endDate.HasValue)
            {
                filter = Builders<RepairHistory>.Filter.And(
                    filter,
                    Builders<RepairHistory>.Filter.Gte(r => r.CompletedAt, startDate.Value),
                    Builders<RepairHistory>.Filter.Lte(r => r.CompletedAt, endDate.Value)
                );
            }

            var history = await _mongoDb.RepairHistory.Find(filter).ToListAsync();
            var workOrders = await _mongoDb.WorkOrders.Find(w => w.AssignedTechnicianId == technician.Id).ToListAsync();

            var report = new ReportDto
            {
                TechnicianName = technician.FullName,
                TotalJobs = workOrders.Count,
                CompletedJobs = history.Count,
                TotalRevenue = history.Sum(h => h.TotalCost),
                AverageTurnaroundTime = CalculateAverageTurnaroundTime(workOrders)
            };

            reports.Add(report);
        }

        return reports;
    }

    public async Task<List<JobTypeReportDto>> GetJobTypeReportsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var filter = Builders<RepairHistory>.Filter.Empty;
        
        if (startDate.HasValue && endDate.HasValue)
        {
            filter = Builders<RepairHistory>.Filter.And(
                Builders<RepairHistory>.Filter.Gte(r => r.CompletedAt, startDate.Value),
                Builders<RepairHistory>.Filter.Lte(r => r.CompletedAt, endDate.Value)
            );
        }

        var history = await _mongoDb.RepairHistory.Find(filter).ToListAsync();
        var devices = await _mongoDb.Devices.Find(_ => true).ToListAsync();
        
        var deviceDict = devices.ToDictionary(d => d.Id, d => d.DeviceType);
        
        var grouped = history
            .GroupBy(h => deviceDict.GetValueOrDefault(h.DeviceId, "Unknown"))
            .Select(g => new JobTypeReportDto
            {
                DeviceType = g.Key,
                Count = g.Count(),
                TotalRevenue = g.Sum(h => h.TotalCost)
            })
            .OrderByDescending(r => r.Count)
            .ToList();

        return grouped;
    }

    public async Task<List<RevenueReportDto>> GetRevenueReportsAsync(DateTime startDate, DateTime endDate)
    {
        var filter = Builders<RepairHistory>.Filter.And(
            Builders<RepairHistory>.Filter.Gte(r => r.CompletedAt, startDate),
            Builders<RepairHistory>.Filter.Lte(r => r.CompletedAt, endDate)
        );

        var history = await _mongoDb.RepairHistory.Find(filter).ToListAsync();
        
        var grouped = history
            .GroupBy(h => h.CompletedAt.Date)
            .Select(g => new RevenueReportDto
            {
                Date = g.Key,
                Revenue = g.Sum(h => h.TotalCost),
                JobCount = g.Count()
            })
            .OrderBy(r => r.Date)
            .ToList();

        return grouped;
    }

    public async Task<Dictionary<string, object>> GetDashboardStatsAsync()
    {
        var totalCustomers = await _mongoDb.Customers.CountDocumentsAsync(_ => true);
        var totalWorkOrders = await _mongoDb.WorkOrders.CountDocumentsAsync(_ => true);
        var pendingWorkOrders = await _mongoDb.WorkOrders.CountDocumentsAsync(w => w.Status == "Pending");
        var inProgressWorkOrders = await _mongoDb.WorkOrders.CountDocumentsAsync(w => w.Status == "In Progress");
        var completedWorkOrders = await _mongoDb.WorkOrders.CountDocumentsAsync(w => w.Status == "Completed");
        
        var thisMonthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var thisMonthHistory = await _mongoDb.RepairHistory.Find(
            r => r.CompletedAt >= thisMonthStart
        ).ToListAsync();
        
        var monthlyRevenue = thisMonthHistory.Sum(h => h.TotalCost);

        return new Dictionary<string, object>
        {
            { "TotalCustomers", totalCustomers },
            { "TotalWorkOrders", totalWorkOrders },
            { "PendingWorkOrders", pendingWorkOrders },
            { "InProgressWorkOrders", inProgressWorkOrders },
            { "CompletedWorkOrders", completedWorkOrders },
            { "MonthlyRevenue", monthlyRevenue }
        };
    }

    private double CalculateAverageTurnaroundTime(List<WorkOrder> workOrders)
    {
        var completedOrders = workOrders.Where(w => w.CompletedAt.HasValue && w.CreatedAt != default).ToList();
        
        if (!completedOrders.Any())
            return 0;

        var totalDays = completedOrders.Sum(w => (w.CompletedAt!.Value - w.CreatedAt).TotalDays);
        return totalDays / completedOrders.Count;
    }
}


