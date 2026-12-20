namespace CargoTracking.Models
{
    public class ShipmentMovement
    {
        public int Id { get; set; }
        public int ShipmentId { get; set; }
        public Shipment? Shipment { get; set; }
        public string status { get; set; } = string.Empty;
        public string LocationInfo  { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
