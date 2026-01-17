using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShortUrl.Domain.Entities;
using ShortUrl.Domain.Enums;

namespace ShortUrl.Infastructure.Data
{
    public class SeedData
    {
        public static async Task InitializeAsync(ShortUrlDbContext context)
        {
            await context.Database.MigrateAsync();

            if (await context.Users.AnyAsync(u => u.Name == "admin"))
            {
                return; 
            }

            var hasher = new PasswordHasher<object>();
            var admin = new User
            {
                Name = "admin",
                PasswordHash = hasher.HashPassword(null, "admin"),
                Role = UserRole.Admin
            };

            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}
