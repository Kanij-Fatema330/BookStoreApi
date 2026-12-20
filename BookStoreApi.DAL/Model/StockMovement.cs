using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Model;

public class StockMovement
{
    [Key]
    public Guid StockMovementId { get; set; }

    [ForeignKey(nameof(Book))]
    public Guid BookId { get; set; }
    public Book? Book { get; set; }

    [Required, MaxLength(20)]
    public string Type { get; set; } = string.Empty; // PurchaseIn, SaleOut, Return

    public int Quantity { get; set; }
    public DateTime Date { get; set; }
    public Guid ReferenceId { get; set; } // order id or sale id
}
