using AutoMapper;
using BookStoreApi.BLL.DTO;
using BookStoreApi.DAL.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace BookStoreApi.BLL.Service
{
    public class AuthService:IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        public AuthService(IUserRepository userRepository, IMapper mapper, IConfiguration config)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _config = config;
        }
        public async Task<ReturningUserDto> GetMe(Guid userId)
        {
            var user=await _userRepository.GetUserById(userId);
            if(user == null)
            {
                throw new Exception("User not found");
            }
            return _mapper.Map<ReturningUserDto>(user);
        }
        public async Task<LoginResponseDto?> Login(LoginDto dto)
        {
            var user = await _userRepository.GetUserByEmail(dto.Email);

            // unknown email, deactivated user or wrong password: same answer (401)
            if (user == null || !user.IsActive) return null;
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHashed)) return null;

            var hours = int.Parse(_config["Jwt:ExpiryHours"] ?? "2");
            var expires = DateTime.UtcNow.AddHours(hours);

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = expires,
                Issuer = _config["Jwt:Issuer"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return new LoginResponseDto
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                ExpiresAt = expires
            };
        }

    }
}
