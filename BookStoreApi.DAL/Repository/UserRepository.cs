using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BookStoreApi.DAL.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateUser (User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveUser(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        public async Task<User?> GetUserById(Guid userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        }
        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<(List<User> item, int total)> GetPage(string? role, bool? isActive, int pageNumber, int pageSize)
        {
            var q = _context.Users.AsQueryable();
            if (!String.IsNullOrWhiteSpace(role))
            {
                q = q.Where(u => u.Role == role);
            }
            if (isActive.HasValue) {
                q = q.Where(u => u.IsActive == isActive.Value);
            }
            var total = await q.CountAsync();      

            var items = await q
                .OrderBy(u => u.Username)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);

        }
    }
}
