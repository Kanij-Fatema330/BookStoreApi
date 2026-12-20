using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class CreatingSaleDto
{
    [Required] public Guid CustomerId { get; set; }
    [Range(0, 1000000000)] public decimal Discount { get; set; }
    [Required, MinLength(1)] public List<CreatingSaleItemDto> Items { get; set; } = new();
}
