using LimePos.Domain.Entities;
using LimePos.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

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

        // =========================
        // CORE TABLOLAR
        // =========================

        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Product> Products { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
        // 🔐 OTP / 2FA TABLOSU
        public DbSet<UserOtp> UserOtps { get; set; }

        // =========================
        // STOK & DEPO
        // =========================

        public DbSet<StockCount> StockCounts { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }
        public DbSet<UserLog>  UserLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 🧱 StockTransfer ilişkileri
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
