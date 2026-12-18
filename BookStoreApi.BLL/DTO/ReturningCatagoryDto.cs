using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.BLL.DTO
{
    public class ReturningCatagoryDto
    {
        public Guid CategoryId { get; set; }
        public string CatagoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
