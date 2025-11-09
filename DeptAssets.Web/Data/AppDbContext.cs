using DeptAssets.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DeptAssets.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Equipment> Equipment => Set<Equipment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Початкові дані ---
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Комп'ютери", Description = "ПК, ноутбуки" },
                new Category { Id = 2, Name = "Мережеве", Description = "Комутатори, роутери" }
            );

            modelBuilder.Entity<Location>().HasData(
                new Location { Id = 1, Name = "Ауд. 201", Building = "Корпус 1", Floor = "2" },
                new Location { Id = 2, Name = "Лаб. мереж", Building = "Корпус 2", Floor = "1" }
            );

            modelBuilder.Entity<Equipment>().HasData(
                new Equipment { Id = 1, Name = "ПК Lenovo", InventoryNumber = "IN-001", Status = EquipmentStatus.InUse, PurchasedAt = new DateTime(2023, 5, 10), CategoryId = 1, LocationId = 1 },
                new Equipment { Id = 2, Name = "Роутер TP-Link", InventoryNumber = "IN-002", Status = EquipmentStatus.InStock, PurchasedAt = new DateTime(2022, 10, 5), CategoryId = 2, LocationId = 2 }
            );
        }
    }
}
