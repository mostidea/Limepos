using LimePos.Infrastructure.Identity.Entities;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LimePos.Infrastructure.Services.Otp;

namespace LimePos.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =====================================
            // 1?? VERÝTABANI
            // =====================================
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // =====================================
            // IDENTITY
            // =====================================
            builder.Services.AddIdentity<AppUser, AppRole>(options =>
            {
                // ?? PAROLA POLÝTÝKASI
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;

                // ?? KULLANICI
                options.User.RequireUniqueEmail = true;

                // ?? LOCKOUT (YANLIÞ GÝRÝÞ HAKKI)
                options.Lockout.MaxFailedAccessAttempts = 3;               // 5 yanlýþ deneme
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); // 15 dk kilit
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // =====================================
            // 3?? COOKIE AYARLARI
            // =====================================
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(14);
                options.SlidingExpiration = true;
            });
            builder.Services.AddScoped<IOtpService, OtpService>();

            // MVC
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // =====================================
            // 4?? MIDDLEWARE
            // =====================================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // =====================================
            // 5?? ROUTING
            // =====================================
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            // =====================================
            // ?? ROLE & SUPER ADMIN SEED
            // =====================================
            await SeedRolesAndSuperAdminAsync(app);

            app.Run();
        }

        // =====================================================
        // ?? ROLE + SUPER ADMIN SEED
        // =====================================================
        private static async Task SeedRolesAndSuperAdminAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            // -------------------------------
            // Roller
            // -------------------------------
            string[] roles = { "SuperAdmin", "Business", "Staff" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new AppRole
                    {
                        Name = role
                    });
                }
            }

            // -------------------------------
            // SuperAdmin Kullanýcý
            // -------------------------------
            string adminEmail = "sema.shn5452@gmail.com";
            string adminPassword = "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Sema Þahin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
            }
            else
            {
                // ?? Var ama FullName boþsa güncelle
                if (string.IsNullOrWhiteSpace(adminUser.FullName))
                {
                    adminUser.FullName = "Sema Þahin";
                    await userManager.UpdateAsync(adminUser);
                }

                // ?? Rol yoksa ekle
                if (!await userManager.IsInRoleAsync(adminUser, "SuperAdmin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
            }
        }
    }
}
