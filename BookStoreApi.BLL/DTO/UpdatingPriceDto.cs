using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class UpdatingPriceDto
{
    [Range(0.01, 1000000)] public decimal Price { get; set; }
}
