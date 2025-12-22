using LimePos.Domain.Entities;
using LimePos.Infrastructure.Identity.Entities;
using LimePos.Infrastructure.Persistence;
using LimePos.Infrastructure.Services.Otp;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LimePos.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =====================================
            // VERÝTABANI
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
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;

                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // =====================================
            // COOKIE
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

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // =====================================
            // MIDDLEWARE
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

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            // =====================================
            // SEED
            // =====================================
            await SeedRolesAndSuperAdminAsync(app);

            app.Run();
        }

        // =====================================================
        // ROLE + COMPANY + SUPER ADMIN SEED
        // =====================================================
        private static async Task SeedRolesAndSuperAdminAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            // -------------------------------
            // ROLLER
            // -------------------------------
            string[] roles = { "SuperAdmin", "Business", "Staff" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new AppRole { Name = role });
                }
            }

            // -------------------------------
            // COMPANY (ÖNCE!)
            // -------------------------------
            var companyName = "LimePOS Merkez";

            var company = await context.Companies
                .FirstOrDefaultAsync(x => x.Name == companyName);

            if (company == null)
            {
                company = new Company
                {
                    Id = Guid.NewGuid(),
                    Name = companyName,
                    CreatedAt = DateTime.UtcNow
                };

                context.Companies.Add(company);
                await context.SaveChangesAsync();
            }

            // -------------------------------
            // SUPER ADMIN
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
                    EmailConfirmed = true,
                    CompanyId = company.Id // ?? EN KRÝTÝK SATIR
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
            }
            else
            {
                if (adminUser.CompanyId == Guid.Empty)
                {
                    adminUser.CompanyId = company.Id;
                }

                if (string.IsNullOrWhiteSpace(adminUser.FullName))
                {
                    adminUser.FullName = "Sema Þahin";
                }

                await userManager.UpdateAsync(adminUser);

                if (!await userManager.IsInRoleAsync(adminUser, "SuperAdmin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
            }
        }
    }
}
