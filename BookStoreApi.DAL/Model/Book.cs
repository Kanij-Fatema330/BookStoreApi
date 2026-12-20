using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Model;

[Index(nameof(ISBN), IsUnique = true)]
public class Book
{
    [Key]
    public Guid BookId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int StockQuantity { get; set; } = 0;
    public int ReorderLevel { get; set; } = 5;
    public bool IsActive { get; set; } = true;

    [ForeignKey(nameof(Catagory))]
    public Guid CatagoryId { get; set; }
    public Catagory? Catagory { get; set; }
}
