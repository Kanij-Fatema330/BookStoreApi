using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class CreatingUserDto
    {
        [Required, MaxLength(100)]
        public string Username { get; set; } 

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } 

        [Required, MinLength(6)]
        public string Password { get; set; } 

        [Required]
        public string Role { get; set; } 
    }
}
