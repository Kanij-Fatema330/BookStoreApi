using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class ResetPasswordDto
    {
        [Required, MinLength(6)]
        public string NewPassword { get; set; }
    }
}
