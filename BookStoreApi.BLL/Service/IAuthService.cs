using BookStoreApi.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.BLL.Service
{
    public interface IAuthService
    {
        Task<ReturningUserDto> GetMe(Guid userId);
        Task<LoginResponseDto>Login(LoginDto dto);
    }
}
