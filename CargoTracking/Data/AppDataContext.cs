using CargoTracking.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoTracking.Data
{
    public class AppDataContext : DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<City> Cities{ get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentMovement> ShipmentMovements { get; set; }

    }
}
