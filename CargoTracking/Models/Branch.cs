namespace CargoTracking.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;

        public int CityId { get; set; }
        public City? City { get; set; }
    }
}
