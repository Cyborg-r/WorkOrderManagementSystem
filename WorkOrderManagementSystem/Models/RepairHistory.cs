using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WorkOrderManagementSystem.Models;

public class RepairHistory
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("workOrderId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string WorkOrderId { get; set; } = string.Empty;

    [BsonElement("workOrderNumber")]
    public string WorkOrderNumber { get; set; } = string.Empty;

    [BsonElement("customerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;

    [BsonElement("deviceId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string DeviceId { get; set; } = string.Empty;

    [BsonElement("diagnosis")]
    public string Diagnosis { get; set; } = string.Empty;

    [BsonElement("partsUsed")]
    public List<PartUsed> PartsUsed { get; set; } = new();

    [BsonElement("laborCost")]
    public decimal LaborCost { get; set; } = 0;

    [BsonElement("totalCost")]
    public decimal TotalCost { get; set; } = 0;

    [BsonElement("technicianId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? TechnicianId { get; set; }

    [BsonElement("technicianNotes")]
    public string TechnicianNotes { get; set; } = string.Empty;

    [BsonElement("completedAt")]
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}


