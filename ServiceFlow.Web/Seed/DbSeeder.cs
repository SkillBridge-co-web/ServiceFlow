using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

            // =====================================================
            // APPLY DATABASE MIGRATIONS
            // =====================================================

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
                                    .Select(error =>
                                        error.Description));

                        throw new InvalidOperationException(
                            $"Could not create role {role}: {errors}");
                    }
                }
            }

            // =====================================================
            // DEMO ADMIN CREDENTIALS
            // =====================================================
            //
            // These credentials are intentionally included so that
            // the application can run immediately after cloning.
            //
            // This is an academic/demo account only.
            // It is NOT the SMTP email account.
            // =====================================================

            const string adminEmail =
                "admin@serviceflow.local";

            const string adminPassword =
                "Admin123";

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
                                .Select(error =>
                                    error.Description));

                    throw new InvalidOperationException(
                        $"Could not create admin user: {errors}");
                }
            }

            // =====================================================
            // MAKE SURE ADMIN IS ACTIVE
            // =====================================================

            if (!admin.IsActive)
            {
                admin.IsActive = true;

                IdentityResult updateResult =
                    await userManager.UpdateAsync(admin);

                if (!updateResult.Succeeded)
                {
                    string errors =
                        string.Join(
                            ", ",
                            updateResult.Errors
                                .Select(error =>
                                    error.Description));

                    throw new InvalidOperationException(
                        $"Could not activate admin user: {errors}");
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
                                .Select(error =>
                                    error.Description));

                    throw new InvalidOperationException(
                        $"Could not assign Admin role: {errors}");
                }
            }
        }
    }
}