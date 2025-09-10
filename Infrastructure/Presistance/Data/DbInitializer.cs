using Domain.Contracts;
using Domain.Entities;
using Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Presistance.Data
{
    public class DbIntializer(
        UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager) : IDbIntializer
    {
        public async Task InitializeIdentityAsync()
        {
            string[] roles = { Roles.Admin, Roles.HR, Roles.Employee };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Admin User
            if (await userManager.FindByEmailAsync("admin@hr.com") == null)
            {
                var admin = new User { UserName = "admin@hr.com", Email = "admin@hr.com" };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // HR User
            if (await userManager.FindByEmailAsync("hr@hr.com") == null)
            {
                var hr = new User { UserName = "hr@hr.com", Email = "hr@hr.com" };
                await userManager.CreateAsync(hr, "Hr@123");
                await userManager.AddToRoleAsync(hr, "HR");
            }

            // Employee User
            var employees = new List<(int Id, string Email)>
            {
                (1, "mostafa.hamed@example.com"),
                (2, "omar.ali@example.com"),
                (3, "sara.hussein@example.com"),
                (4, "ahmed.khaled@example.com"),
                (5, "nour.samir@example.com"),
                (6, "youssef.mahmoud@example.com"),
                (7, "mona.ibrahim@example.com"),
                (8, "karim.fathy@example.com"),
                (9, "hala.adel@example.com"),
                (10, "tarek.gamal@example.com"),
                (11, "laila.mostafa@example.com"),
                (12, "hossam.amin@example.com")
            };

            foreach (var emp in employees)
            {
                if (await userManager.FindByEmailAsync(emp.Email) == null)
                {
                    var user = new User
                    {
                        UserName = emp.Email,
                        Email = emp.Email,
                        EmployeeId = emp.Id
                    };

                    await userManager.CreateAsync(user, "Emp@123");
                    await userManager.AddToRoleAsync(user, "Employee");
                }
            }
        }
    }
}
