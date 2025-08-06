using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserManagementSystemApi.Entities;

namespace UserManagementSystemApi.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<DbInitializer>>();

                try
                {
                    logger.LogInformation("Applying pending database migrations for Identity API...");
                    await context.Database.MigrateAsync();
                    logger.LogInformation("Identity API database migrations applied successfully.");

                    string adminRoleName = "Admin";
                    string userRoleName = "User";

                    // إنشاء دور Admin
                    if (!await roleManager.RoleExistsAsync(adminRoleName))
                    {
                        logger.LogInformation("Creating Admin role in Identity API...");
                        var result = await roleManager.CreateAsync(new IdentityRole(adminRoleName));
                        if (result.Succeeded)
                        {
                            logger.LogInformation("Admin role created successfully in Identity API.");
                        }
                        else
                        {
                            logger.LogError("Error creating Admin role in Identity API: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                        }
                    }

                    // إنشاء دور User
                    if (!await roleManager.RoleExistsAsync(userRoleName))
                    {
                        logger.LogInformation("Creating User role in Identity API...");
                        var result = await roleManager.CreateAsync(new IdentityRole(userRoleName));
                        if (result.Succeeded)
                        {
                            logger.LogInformation("User role created successfully in Identity API.");
                        }
                        else
                        {
                            logger.LogError("Error creating User role in Identity API: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                        }
                    }

                    // تهيئة مستخدم مسؤول افتراضي
                    string adminEmail = "admin@identity.com"; // تغيير البريد الإلكتروني لتمييزه عن المستخدمين الآخرين
                    string adminPassword = "AdminPassword123!";

                    var adminUser = await userManager.FindByEmailAsync(adminEmail);

                    if (adminUser == null)
                    {
                        logger.LogInformation("Creating default Admin user in Identity API...");
                        adminUser = new ApplicationUser
                        {
                            UserName = "admin_identity",
                            Email = adminEmail,
                            EmailConfirmed = true,
                            FirstName = "Super",
                            LastName = "Admin",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        var result = await userManager.CreateAsync(adminUser, adminPassword);
                        if (result.Succeeded)
                        {
                            logger.LogInformation("Default Admin user created successfully in Identity API.");
                            if (!await userManager.IsInRoleAsync(adminUser, adminRoleName))
                            {
                                var roleAssignResult = await userManager.AddToRoleAsync(adminUser, adminRoleName);
                                if (roleAssignResult.Succeeded)
                                {
                                    logger.LogInformation("Admin role assigned to default Admin user in Identity API.");
                                }
                                else
                                {
                                    logger.LogError("Error assigning Admin role to default Admin user in Identity API: {Errors}", string.Join(", ", roleAssignResult.Errors.Select(e => e.Description)));
                                }
                            }
                        }
                        else
                        {
                            logger.LogError("Error creating default Admin user in Identity API: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                        }
                    }
                    else
                    {
                        logger.LogInformation("Default Admin user already exists in Identity API. Checking role assignment...");
                        if (!await userManager.IsInRoleAsync(adminUser, adminRoleName))
                        {
                            var roleAssignResult = await userManager.AddToRoleAsync(adminUser, adminRoleName);
                            if (roleAssignResult.Succeeded)
                            {
                                logger.LogInformation("Admin role assigned to existing Admin user in Identity API.");
                            }
                            else
                            {
                                logger.LogError("Error assigning Admin role to existing Admin user in Identity API: {Errors}", string.Join(", ", roleAssignResult.Errors.Select(e => e.Description)));
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while seeding the Identity API database.");
                }
            }
        }
    }
}
