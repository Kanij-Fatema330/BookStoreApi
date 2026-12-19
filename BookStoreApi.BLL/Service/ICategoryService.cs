using BookStoreApi.BLL.DTO;

namespace BookStoreApi.BLL.Service
{
    public interface ICategoryService
    {
        Task<List<ReturningCatagoryDto>> GetAll();
        Task<ReturningCatagoryDto?> GetById(Guid categoryId);
        Task<ReturningCatagoryDto?> AddCategory(CreatingCatagoryDto dto, Guid adminId);
        Task<bool> UpdateCategory(Guid categoryId, UpdatingCatagoryDto dto, Guid adminId);
        Task<bool> Remove(Guid categoryId, Guid adminId);
    }
}