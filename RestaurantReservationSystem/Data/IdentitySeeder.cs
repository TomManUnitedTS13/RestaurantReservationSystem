using Microsoft.AspNetCore.Identity;
using RestaurantReservationSystem.Models;

namespace RestaurantReservationSystem.Data
{
    public class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider rootServices)
        {
            using var scope = rootServices.CreateScope();

            var services = scope.ServiceProvider;
            var roleManager = services.GetRequiredService<RoleManager<Role>>();
            var userManager = services.GetRequiredService<UserManager<User>>();
            var configuration = services.GetRequiredService<IConfiguration>();

            string[] roleNames = { "Admin", "Customer", "Staff" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new Role { Name = roleName });

                    EnsureSucceeded(roleResult);
                }
            }

            var name = GetRequired(configuration, "Admin1:Name");
            var email = GetRequired(configuration, "Admin1:Email");
            var phone = GetRequired(configuration, "Admin1:Phone");
            var password = GetRequired(configuration, "Admin1:Password");

            var admin = await userManager.FindByNameAsync(phone);

            if (admin == null)
            {
                admin = new User
                {
                    UserName = phone,
                    Email = email,
                    PhoneNumber = phone,
                    Name = name,
                    CreatedAt = DateTime.UtcNow,
                    Image = "https://example.com/default-profile-image.png"
                };
                var createResult = await userManager.CreateAsync(admin, password);
                EnsureSucceeded(createResult);
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
                EnsureSucceeded(roleResult);
            }
        }

        private static string GetRequired(IConfiguration configuration, string key)
        {
            return configuration[key]?? throw new InvalidOperationException($"Thiếu cấu hình bắt buộc: {key}");
        }

        private static void EnsureSucceeded(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Seed Identity thất bại: {errors}");
            }
        }
    }
}
