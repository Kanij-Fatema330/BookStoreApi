using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class UpdatingCatagoryDto
    {
        [Required, MaxLength(80)]
        public string CatagoryName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }
    }
}
