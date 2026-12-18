using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class LoginResponseDto
    {
        public string Token { get; set; } 
        public string Username { get; set; } 
        public string Role { get; set; } 
        public DateTime ExpiresAt { get; set; }
    }
}
