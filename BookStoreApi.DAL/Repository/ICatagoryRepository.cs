using BookStoreApi.DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.DAL.Repository
{
    public interface ICatagoryRepository
    {
        Task AddCatagory(Catagory category);
        Task UpdateCatagory(Catagory category);
        Task RemoveCatagory(Catagory category);
        Task<Catagory?> GetCatagoryById(Guid categoryId);
        Task<Catagory?> GetCatagoryByName(string name);
        Task<List<Catagory>> GetAllCatagories();
        Task<bool> HasBook(Guid categoryId);

    }
}
