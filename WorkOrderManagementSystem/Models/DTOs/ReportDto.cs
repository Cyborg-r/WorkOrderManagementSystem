namespace WorkOrderManagementSystem.Models.DTOs;

public class ReportDto
{
    public string TechnicianName { get; set; } = string.Empty;
    public int TotalJobs { get; set; }
    public int CompletedJobs { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageTurnaroundTime { get; set; } // in days
}

public class JobTypeReportDto
{
    public string DeviceType { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class RevenueReportDto
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
    public int JobCount { get; set; }
}


