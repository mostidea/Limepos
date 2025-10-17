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

        // Gerektiğinde model konfigürasyonu yapılacak yer
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
