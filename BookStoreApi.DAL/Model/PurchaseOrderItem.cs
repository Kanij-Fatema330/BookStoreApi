using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Model;

public class PurchaseOrderItem
{
    [Key]
    public Guid PurchaseOrderItemId { get; set; }

    [ForeignKey(nameof(PurchaseOrder))]
    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }

    [ForeignKey(nameof(Book))]
    public Guid BookId { get; set; }
    public Book? Book { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitCost { get; set; }
}
