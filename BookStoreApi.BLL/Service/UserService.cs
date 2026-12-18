using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        private readonly IAuditService _audit;

        private static readonly string[] ValidRoles =
            { Roles.Admin, Roles.Manager, Roles.SalesExecutive };

        public UserService(IUserRepository repo, IMapper mapper, IAuditService audit)
        {
            _repo = repo;
            _mapper = mapper;
            _audit = audit;
        }

        public async Task<PagedResult<ReturningUserDto>> GetPage(
            string? role, bool? isActive, int pageNumber, int pageSize)
        {
            var (items, total) = await _repo.GetPage(role, isActive, pageNumber, pageSize);

            return new PagedResult<ReturningUserDto>
            {
                TotalCount = total,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Items = _mapper.Map<List<ReturningUserDto>>(items)
            };
        }

        public async Task<ReturningUserDto?> GetById(Guid userId)
        {
            var user = await _repo.GetUserById(userId);
            if (user == null) return null;                     

            return _mapper.Map<ReturningUserDto>(user);
        }

        public async Task<ReturningUserDto?> AddUser(CreatingUserDto dto, Guid adminId)
        {
            if (!ValidRoles.Contains(dto.Role)) return null;                 
            if (await _repo.GetUserByEmail(dto.Email) != null) return null;  

            var user = _mapper.Map<User>(dto);
            user.UserId = Guid.NewGuid();
            user.PasswordHashed = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;

            await _repo.AddUser(user);
            await _audit.Log(adminId, "Create", "User", user.UserId.ToString());

            return _mapper.Map<ReturningUserDto>(user);
        }

        public async Task<bool> UpdateUser(Guid userId, UpdatingUserDto dto, Guid adminId)
        {
            var user = await _repo.GetUserById(userId);
            if (user == null) return false;                       

            if (!ValidRoles.Contains(dto.Role)) return false;    

            
            var other = await _repo.GetUserByEmail(dto.Email);
            if (other != null && other.UserId != userId) return false;

            _mapper.Map(dto, user);       
            await _repo.UpdateUser(user);
            await _audit.Log(adminId, "Update", "User", userId.ToString());

            return true;
        }

        public async Task<bool> SetActive(Guid userId, bool isActive, Guid adminId)
        {
            var user = await _repo.GetUserById(userId);
            if (user == null) return false;                      

            if (userId == adminId && !isActive) return false;     

            user.IsActive = isActive;
            await _repo.UpdateUser(user);
            await _audit.Log(adminId, isActive ? "Activate" : "Deactivate", "User", userId.ToString());

            return true;
        }

        public async Task<bool> ResetPassword(Guid userId, string newPassword, Guid adminId)
        {
            var user = await _repo.GetUserById(userId);
            if (user == null) return false;                      

            user.PasswordHashed = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _repo.UpdateUser(user);
            await _audit.Log(adminId, "ResetPassword", "User", userId.ToString());

            return true;
        }

        public async Task<bool> Remove(Guid userId, Guid adminId)
        {
            var user = await _repo.GetUserById(userId);
            if (user == null) return false;                       

            if (userId == adminId) return false;                  

            await _repo.RemoveUser(user);
            await _audit.Log(adminId, "Delete", "User", userId.ToString());

            return true;
        }
    }
}