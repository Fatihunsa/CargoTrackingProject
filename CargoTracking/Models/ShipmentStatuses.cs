namespace CargoTracking.Models
{
    // Shipment.CurrentStatus ve ShipmentMovement.status alanlarında kullanılan değerler
    public static class ShipmentStatuses
    {
        public const string Created = "Created";
        public const string InTransit = "InTransit";
        public const string AtBranch = "AtBranch";
        public const string OutForDelivery = "OutForDelivery";
        public const string Delivered = "Delivered";

        // Hareket eklerken seçilebilecek durumlar. Created yalnızca gönderi oluşturulurken atanır.
        public static readonly string[] MovementStatuses =
            { InTransit, AtBranch, OutForDelivery, Delivered };
    }
}
