using BookStoreApi.BLL.DTO;

namespace BookStoreApi.BLL.Service
{
    public interface IUserService
    {
        Task<PagedResult<ReturningUserDto>> GetPage(string? role, bool? isActive, int pageNumber, int pageSize);
        Task<ReturningUserDto?> GetById(Guid userId);
        Task<ReturningUserDto?> AddUser(CreatingUserDto dto, Guid adminId);
        Task<bool> UpdateUser(Guid userId, UpdatingUserDto dto, Guid adminId);
        Task<bool> SetActive(Guid userId, bool isActive, Guid adminId);
        Task<bool> ResetPassword(Guid userId, string newPassword, Guid adminId);
        Task<bool> Remove(Guid userId, Guid adminId);
    }
}