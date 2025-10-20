using LimePos.Infrastructure.Identity;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;


namespace LimePos.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ? 1?? Veritabaný baðlantýsý (appsettings.json'daki ConnectionStrings kýsmýna göre)
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ? 2?? Identity yapýlandýrmasý
            builder.Services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // ? 3?? Cookie ayarlarý (login olmayaný yönlendir)
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";         // Giriþ sayfasý
                options.LogoutPath = "/Account/Logout";       // Çýkýþ sayfasý
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(14);
                options.SlidingExpiration = true;
            });

            // MVC desteði
            builder.Services.AddControllersWithViews();
            //// ? EPPlus lisans tanýmlamasý (.NET 9 + EPPlus 8 uyumlu)
            //ExcelPackage.License = new LicenseOptions
            //{
            //    LicenseContext = LicenseContext.NonCommercial
            //};

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // ? 4?? Middleware pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // ? Kimlik doðrulama
            app.UseAuthentication();
            app.UseAuthorization();

            // ? 5?? Controller yönlendirmesi
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
