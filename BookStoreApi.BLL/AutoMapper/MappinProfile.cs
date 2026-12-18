using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Model;

namespace BookStoreApi.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
          
            CreateMap<CreatingUserDto, User>();
            CreateMap<UpdatingUserDto, User>();
            CreateMap<User, ReturningUserDto>();

           
            CreateMap<CreatingCatagoryDto, Catagory>();
            CreateMap<UpdatingCatagoryDto, Catagory>();
            CreateMap<Catagory, ReturningCatagoryDto>();

          
            CreateMap<AuditLog, ReturningAuditLogDto>();
        }
    }
}