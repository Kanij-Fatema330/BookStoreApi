using Microsoft.EntityFrameworkCore;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.DAL.EF
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            // if an admin already exists, do nothing
            if (await db.Users.AnyAsync(u => u.Role == Roles.Admin))
                return;

            var admin = new User
            {
                UserId = Guid.NewGuid(),
                Username = "System Admin",
                Email = "admin@bookstore.com",
                PasswordHashed = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = Roles.Admin,
                IsActive = true
            };

            await db.Users.AddAsync(admin);
            await db.SaveChangesAsync();
        }
    }
}