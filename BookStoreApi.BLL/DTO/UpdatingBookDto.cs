using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class UpdatingBookDto
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Author { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string ISBN { get; set; } = string.Empty;
    [Range(0.01, 1000000)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int ReorderLevel { get; set; } = 5;
    [Required] public Guid CatagoryId { get; set; }
    public bool IsActive { get; set; } = true;
}
