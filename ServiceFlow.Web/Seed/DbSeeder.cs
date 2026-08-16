using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ServiceFlow.Data.Data;
using ServiceFlow.Data.Identity;

namespace ServiceFlow.Web.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services)
        {
            using IServiceScope scope =
                services.CreateScope();

            ApplicationDbContext context =
                scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

            UserManager<ApplicationUser> userManager =
                scope.ServiceProvider
                    .GetRequiredService<UserManager<ApplicationUser>>();

            RoleManager<IdentityRole> roleManager =
                scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

            IConfiguration configuration =
                scope.ServiceProvider
                    .GetRequiredService<IConfiguration>();

            // Apply pending migrations
            await context.Database.MigrateAsync();

            // =====================================================
            // CREATE ROLES
            // =====================================================

            string[] roles =
            {
                "Admin",
                "Sales",
                "Technician"
            };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    IdentityResult roleResult =
                        await roleManager.CreateAsync(
                            new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        string errors =
                            string.Join(
                                ", ",
                                roleResult.Errors
                                    .Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Could not create role {role}: {errors}");
                    }
                }
            }

            // =====================================================
            // READ ADMIN CREDENTIALS FROM USER SECRETS
            // =====================================================

            string? adminEmail =
                configuration["SeedAdmin:Email"];

            string? adminPassword =
                configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin seed credentials are missing. " +
                    "Configure SeedAdmin:Email and " +
                    "SeedAdmin:Password in User Secrets.");
            }

            // =====================================================
            // CREATE ADMIN
            // =====================================================

            ApplicationUser? admin =
                await userManager.FindByEmailAsync(
                    adminEmail);

            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    FullName =
                        "System Administrator",

                    UserName =
                        adminEmail,

                    Email =
                        adminEmail,

                    EmailConfirmed =
                        true,

                    IsActive =
                        true
                };

                IdentityResult userResult =
                    await userManager.CreateAsync(
                        admin,
                        adminPassword);

                if (!userResult.Succeeded)
                {
                    string errors =
                        string.Join(
                            ", ",
                            userResult.Errors
                                .Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Could not create admin user: {errors}");
                }
            }

            // =====================================================
            // ASSIGN ADMIN ROLE
            // =====================================================

            if (!await userManager.IsInRoleAsync(
                    admin,
                    "Admin"))
            {
                IdentityResult roleResult =
                    await userManager.AddToRoleAsync(
                        admin,
                        "Admin");

                if (!roleResult.Succeeded)
                {
                    string errors =
                        string.Join(
                            ", ",
                            roleResult.Errors
                                .Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Could not assign Admin role: {errors}");
                }
            }
        }
    }
}