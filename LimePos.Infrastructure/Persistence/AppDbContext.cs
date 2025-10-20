using LimePos.Domain.Entities;
using LimePos.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace LimePos.Infrastructure.Persistence
{
    // Bu sınıf veritabanına bağlanır
    // Hem Identity tablolarını hem kendi tablolarımızı içerir
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Şirket tablomuz (Tenant)
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Product> Products { get; set; }

        public DbSet<StockCount> StockCounts { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }

        // Gerektiğinde model konfigürasyonu yapılacak yer
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 🧱 StockTransfer için özel ilişki konfigürasyonu
            builder.Entity<StockTransfer>()
                .HasOne(x => x.FromWarehouse)
                .WithMany()
                .HasForeignKey(x => x.FromWarehouseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StockTransfer>()
                .HasOne(x => x.ToWarehouse)
                .WithMany()
                .HasForeignKey(x => x.ToWarehouseId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
