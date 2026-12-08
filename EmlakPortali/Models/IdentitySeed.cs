using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public static class IdentitySeed
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            await MigrateDatabase(context);

            foreach (var roleName in new[] { "Admin", "Uye" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new AppRole { Name = roleName });
                }
            }

            var admin = await CreateUser(userManager, "admin", "Admin123", "Gamze Tonbaz", "admin@gamzeemlak.com", "admin.png", "Admin");
            var uye = await CreateUser(userManager, "uye", "Uye123", "Deneme Üye", "uye@gamzeemlak.com", "no-img.png", "Uye");
            var ayse = await CreateUser(userManager, "ayse", "Ayse123", "Ayşe Demir", "ayse@mail.com", "no-img.png", "Uye");
            await CreateUser(userManager, "resul", "Resul123", "Resul", "resul@mail.com", "no-img.png", "Uye");
            await CreateUser(userManager, "funda", "Funda123", "Funda", "funda@mail.com", "no-img.png", "Uye");
            await CreateUser(userManager, "asya", "Asya123", "Asya", "asya@mail.com", "no-img.png", "Uye");

            if (!context.Conversations.Any())
            {
                var tarih = new DateTime(2026, 11, 28, 10, 15, 0);

                var conversation1 = new Conversation { ListingId = 1, UserId = uye.Id, LastMessageDate = tarih.AddMinutes(47), IsActive = true, Created = tarih, Updated = tarih };
                conversation1.Messages = new List<Message>
                {
                    new Message { SenderId = uye.Id, Text = "Merhaba, daire hala satılık mı? Hafta sonu görmek istiyorum.", FromAgent = false, IsRead = true, IsActive = true, Created = tarih, Updated = tarih },
                    new Message { SenderId = admin.Id, Text = "Merhaba, evet satılık. Cumartesi saat 14:00 sizin için uygun mu?", FromAgent = true, IsRead = true, IsActive = true, Created = tarih.AddMinutes(25), Updated = tarih.AddMinutes(25) },
                    new Message { SenderId = uye.Id, Text = "Uygun, teşekkür ederim. Görüşmek üzere.", FromAgent = false, IsRead = false, IsActive = true, Created = tarih.AddMinutes(47), Updated = tarih.AddMinutes(47) }
                };

                var conversation2 = new Conversation { ListingId = 2, UserId = ayse.Id, LastMessageDate = tarih.AddHours(3), IsActive = true, Created = tarih.AddHours(3), Updated = tarih.AddHours(3) };
                conversation2.Messages = new List<Message>
                {
                    new Message { SenderId = ayse.Id, Text = "Kira fiyatında pazarlık payı var mı? Evcil hayvan kabul ediliyor mu?", FromAgent = false, IsRead = false, IsActive = true, Created = tarih.AddHours(3), Updated = tarih.AddHours(3) }
                };

                context.Conversations.AddRange(conversation1, conversation2);
                await context.SaveChangesAsync();
            }
        }

        private static async Task MigrateDatabase(AppDbContext context)
        {
            var connectionString = context.Database.GetConnectionString() ?? "";
            var isLocalDb = connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase);

            for (int deneme = 1; deneme <= 5; deneme++)
            {
                if (isLocalDb)
                {
                    StartLocalDb();
                }
                try
                {
                    await context.Database.MigrateAsync();
                    return;
                }
                catch (Microsoft.Data.SqlClient.SqlException) when (deneme < 5)
                {
                    await Task.Delay(3000);
                }
            }
        }

        private static void StartLocalDb()
        {
            try
            {
                var startInfo = new System.Diagnostics.ProcessStartInfo("sqllocaldb", "start MSSQLLocalDB")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using var process = System.Diagnostics.Process.Start(startInfo);
                process?.WaitForExit(30000);
            }
            catch (Exception)
            {
            }
        }

        private static async Task<AppUser> CreateUser(UserManager<AppUser> userManager, string userName, string password, string fullName, string email, string photoUrl, string role)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser { UserName = userName, Email = email, FullName = fullName, PhotoUrl = photoUrl, Created = DateTime.Now };
                await userManager.CreateAsync(user, password);
                await userManager.AddToRoleAsync(user, role);
            }
            return user;
        }
    }
}
