using BookStoreApi.DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.DAL.Repository
{
    public interface IUserRepository
    {
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task RemoveUser(User user);
        Task<User?> GetUserById(Guid userId);
        Task<User?> GetUserByEmail(string email);
        Task<(List<User> item, int total)> GetPage(String? role, bool? isActive, int pageNumber, int pageSize);
    }
}
