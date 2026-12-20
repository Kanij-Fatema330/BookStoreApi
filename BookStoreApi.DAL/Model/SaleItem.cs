using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Model;

public class SaleItem
{
    [Key]
    public Guid SaleItemId { get; set; }

    [ForeignKey(nameof(Sale))]
    public Guid SaleId { get; set; }
    public Sale? Sale { get; set; }

    [ForeignKey(nameof(Book))]
    public Guid BookId { get; set; }
    public Book? Book { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}
