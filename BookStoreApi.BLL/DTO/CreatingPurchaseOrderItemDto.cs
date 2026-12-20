using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class CreatingPurchaseOrderItemDto
{
    [Required] public Guid BookId { get; set; }
    [Range(1, 100000)] public int Quantity { get; set; }
    [Range(0.01, 1000000)] public decimal UnitCost { get; set; }
}
