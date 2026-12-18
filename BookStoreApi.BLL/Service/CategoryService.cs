using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;
using BookStoreApi.DAL.repositories;
using BookStoreApi.DAL.Repository;

namespace BookStoreApi.BLL.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICatagoryRepository _repo;
        private readonly IMapper _mapper;
        private readonly IAuditService _audit;

        public CategoryService(ICatagoryRepository repo, IMapper mapper, IAuditService audit)
        {
            _repo = repo;
            _mapper = mapper;
            _audit = audit;
        }

        public async Task<List<ReturningCatagoryDto>> GetAll()
        {
            var list = await _repo.GetAllCatagories();
            return _mapper.Map<List<ReturningCatagoryDto>>(list);
        }

        public async Task<ReturningCatagoryDto?> GetById(Guid categoryId)
        {
            var category = await _repo.GetCatagoryById(categoryId);
            if (category == null) return null;                    

            return _mapper.Map<ReturningCatagoryDto>(category);
        }

        public async Task<ReturningCatagoryDto?> AddCategory(CreatingCatagoryDto dto, Guid adminId)
        {
            if (await _repo.GetCatagoryByName(dto.CatagoryName) != null) return null;   

            var category = _mapper.Map<Catagory>(dto);
            category.CatagoryId = Guid.NewGuid();

            await _repo.AddCatagory(category);
            await _audit.Log(adminId, "Create", "Category", category.CatagoryId.ToString());

            return _mapper.Map<ReturningCatagoryDto>(category);
        }

        public async Task<bool> UpdateCategory(Guid categoryId, UpdatingCatagoryDto dto, Guid adminId)
        {
            var category = await _repo.GetCatagoryById(categoryId);
            if (category == null) return false;                   

           
            var other = await _repo.GetCatagoryByName(dto.CatagoryName);
            if (other != null && other.CatagoryId != categoryId) return false;

            _mapper.Map(dto, category);                           
            await _repo.UpdateCatagory(category);
            await _audit.Log(adminId, "Update", "Category", categoryId.ToString());

            return true;
        }

        public async Task<bool> Remove(Guid categoryId, Guid adminId)
        {
            var category = await _repo.GetCatagoryById(categoryId);
            if (category == null) return false;                   

            if (await _repo.HasBook(categoryId)) return false;   

            await _repo.RemoveCatagory(category);
            await _audit.Log(adminId, "Delete", "Category", categoryId.ToString());

            return true;
        }
    }
}