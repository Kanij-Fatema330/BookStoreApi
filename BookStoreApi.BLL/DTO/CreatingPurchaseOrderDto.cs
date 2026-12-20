using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class CreatingPurchaseOrderDto
{
    [Required] public Guid SupplierId { get; set; }
    [Required, MinLength(1)] public List<CreatingPurchaseOrderItemDto> Items { get; set; } = new();
}
