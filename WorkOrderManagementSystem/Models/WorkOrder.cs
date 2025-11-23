using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WorkOrderManagementSystem.Models;

public class WorkOrder
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("workOrderNumber")]
    public string WorkOrderNumber { get; set; } = string.Empty;

    [BsonElement("customerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;

    [BsonElement("deviceId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string DeviceId { get; set; } = string.Empty;

    [BsonElement("status")]
    public string Status { get; set; } = "Pending"; // Pending, In Progress, Completed, Cancelled

    [BsonElement("diagnosis")]
    public string Diagnosis { get; set; } = string.Empty;

    [BsonElement("partsUsed")]
    public List<PartUsed> PartsUsed { get; set; } = new();

    [BsonElement("laborCost")]
    public decimal LaborCost { get; set; } = 0;

    [BsonElement("totalCost")]
    public decimal TotalCost { get; set; } = 0;

    [BsonElement("assignedTechnicianId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssignedTechnicianId { get; set; }

    [BsonElement("technicianNotes")]
    public string TechnicianNotes { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("completedAt")]
    public DateTime? CompletedAt { get; set; }

    [BsonElement("createdBy")]
    public string CreatedBy { get; set; } = string.Empty;
}

public class PartUsed
{
    [BsonElement("partName")]
    public string PartName { get; set; } = string.Empty;

    [BsonElement("quantity")]
    public int Quantity { get; set; } = 1;

    [BsonElement("unitPrice")]
    public decimal UnitPrice { get; set; } = 0;

    [BsonElement("totalPrice")]
    public decimal TotalPrice { get; set; } = 0;
}


