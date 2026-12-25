namespace CargoTracking.DTOs
{
    // Takip sorgusu herkese açık olduğu için ad ve adres bilgileri burada yer almaz.
    public class ShipmentTrackingDTO
    {
        public string TrackingNumber { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
        public string? OriginCity { get; set; }
        public string? DestinationCity { get; set; }
        public string? CurrentBranch { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public List<ShipmentMovementDTO> Movements { get; set; } = new List<ShipmentMovementDTO>();
    }

    public class ShipmentMovementDTO
    {
        public string Status { get; set; } = string.Empty;
        public string LocationInfo { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; }
    }
}
