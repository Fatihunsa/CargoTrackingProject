namespace CargoTracking.Models
{
    public class Shipment
    {
        public int Id { get; set; }
        public string TrackingNumber { get; set; }=string.Empty;
        public string SenderName {  get; set; }=string.Empty;
        public string ReceiverName {  get; set; }=string.Empty;
        public string ReceiverAddress { get; set; }=string.Empty;
        public int OriginCityId {  get; set; }
        public int DestinationCityId { get; set; }
        public int?CurrentBranchId { get; set; }
        public string CurrentStatus { get; set; } = "Created";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeliveredAt { get; set; }
        public ICollection<ShipmentMovement> Movements { get; set; } = new List<ShipmentMovement>();
    }


    }

