using System.ComponentModel.DataAnnotations;

namespace CargoTracking.DTOs
{
    public class ShipmentCreateDTO
    {
        [Required, MaxLength(100)]
        public string SenderName { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string ReceiverName { get; set; } = string.Empty;
        [Required, MaxLength(500)]
        public string ReceiverAddress { get; set; } = string.Empty;
        public int OriginCityId { get; set; }
        public int DestinationCityId { get; set; }
    }
}
