using HayvanSahiplenme.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HayvanSahiplenme.Data
{
    /// <summary>
    /// Uygulama açılışında rolleri ve (yapılandırılmışsa) admin kullanıcısını oluşturur.
    /// Admin e-posta/şifresi koda veya appsettings.json'a yazılmaz; user-secrets ya da
    /// ortam değişkenlerinden (AdminKullanici__Email, AdminKullanici__Sifre) okunur.
    /// </summary>
    public static class RolSeed
    {
        public const string Admin = "Admin";
        public const string Uye = "Uye";

        public static readonly string[] Roller = { Admin, Uye };

        public static async Task SeedAsync(IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(RolSeed));
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<Kullanici>>();
            var configuration = services.GetRequiredService<IConfiguration>();

            foreach (var rol in Roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    var sonuc = await roleManager.CreateAsync(new IdentityRole(rol));
                    if (sonuc.Succeeded)
                        logger.LogInformation("'{Rol}' rolü oluşturuldu.", rol);
                    else
                        logger.LogError("'{Rol}' rolü oluşturulamadı: {Hatalar}", rol, Hatalar(sonuc));
                }
            }

            var email = configuration["AdminKullanici:Email"];
            var sifre = configuration["AdminKullanici:Sifre"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
            {
                logger.LogWarning("AdminKullanici:Email veya AdminKullanici:Sifre tanımlı değil; admin kullanıcısı oluşturulmadı.");
                return;
            }

            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new Kullanici { UserName = email, Email = email, EmailConfirmed = true };
                var sonuc = await userManager.CreateAsync(admin, sifre);
                if (!sonuc.Succeeded)
                {
                    logger.LogError("Admin kullanıcısı oluşturulamadı: {Hatalar}", Hatalar(sonuc));
                    return;
                }
                logger.LogInformation("Admin kullanıcısı oluşturuldu: {Email}", email);
            }

            if (!await userManager.IsInRoleAsync(admin, Admin))
            {
                await userManager.AddToRoleAsync(admin, Admin);
                logger.LogInformation("{Email} kullanıcısına Admin rolü verildi.", email);
            }
        }

        private static string Hatalar(IdentityResult sonuc) =>
            string.Join(", ", sonuc.Errors.Select(e => e.Description));
    }
}
