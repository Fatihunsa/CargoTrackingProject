using System.ComponentModel.DataAnnotations;

namespace CargoTracking.DTOs
{
    public class ShipmentMovementCreateDTO
    {
        [Required]
        public string Status { get; set; } = string.Empty;
        [Required, MaxLength(200)]
        public string LocationInfo { get; set; } = string.Empty;
        // Gönderi bir şubedeyse şubenin Id'si
        public int? BranchId { get; set; }
    }
}
