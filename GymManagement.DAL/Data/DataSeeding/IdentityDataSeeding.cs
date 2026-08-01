using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagement.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            CancellationToken ct = default)
        {
            try
            {
                var hasUsers = await userManager.Users.AnyAsync(ct);
                var hasRoles = await roleManager.Roles.AnyAsync(ct);
                if (hasRoles && hasUsers) return;

                var roles = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin")
            };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name!))
                    {
                        var roleResult = await roleManager.CreateAsync(role); // return identity result
                        if (!roleResult.Succeeded)
                        {
                            logger.LogError($"Failed To Create Role {role.Name} : {string.Join(" ; ", roleResult.Errors.Select(e => e.Description))}");
                        }
                    }
                }

                if (!hasUsers)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Manar",
                        LastName = "Awad",
                        Email = "ManarAwad@gmail.com",
                        UserName = "ManarAwad",
                        PhoneNumber = "1234567890"
                    };
                    await userManager.CreateAsync(MainAdmin, "P@ssw0rd"); // return Identity result 
                    await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin"); // return Identity result 

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Ahmed",
                        LastName = "Awad",
                        Email = "AhmedAwad@gmail.com",
                        UserName = "AhmedAwad",
                        PhoneNumber = "1234567891"
                    };
                    await userManager.CreateAsync(Admin, "P@ssw0rd"); // return Identity result 
                    await userManager.AddToRoleAsync(Admin, "Admin"); // return Identity result
                                                                      // 
                    logger.LogInformation($"Identity Data Seeded");
                }

                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex , "Identity Seeding Failed");
                return;
            }
        }
    }
}
