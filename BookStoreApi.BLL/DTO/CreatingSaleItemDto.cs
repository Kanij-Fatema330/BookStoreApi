using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.BLL.DTO;


public class CreatingSaleItemDto
{
    [Required] public Guid BookId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
}
