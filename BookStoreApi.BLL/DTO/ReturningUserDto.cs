using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class ReturningUserDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } 
        public string Email { get; set; } 
        public string Role { get; set; } 
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
