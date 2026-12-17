using BookStoreApi.DAL.EF;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.repositories
{
    public class CategoryRepository : ICatagoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddCatagory(Catagory category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCatagory(Catagory category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveCatagory(Catagory category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task<Catagory?> GetCatagoryById(Guid categoryId)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.CatagoryId == categoryId);
        }

        public async Task<Catagory?> GetCatagoryByName(string name)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.CatagoryName == name);
        }

        public async Task<List<Catagory>> GetAllCatagories()
        {
            return await _context.Categories.OrderBy(c => c.CatagoryName).ToListAsync();
        }

        public Task<bool> HasBook(Guid categoryId)
        {
            // TODO: after the Manager's Book model is merged, replace with:
            // return _context.Books.AnyAsync(b => b.CategoryId == categoryId);
            return Task.FromResult(false);
        }
    }
}