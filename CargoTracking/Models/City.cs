namespace CargoTracking.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PlateCode { get; set; } = string.Empty;
        public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    }
}
