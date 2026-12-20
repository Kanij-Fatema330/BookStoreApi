using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Model;

public class PurchaseOrder
{
    [Key]
    public Guid PurchaseOrderId { get; set; }

    [ForeignKey(nameof(Supplier))]
    public Guid SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public Guid CreatedByUserId { get; set; }
    public DateTime OrderDate { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Received, Cancelled

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public List<PurchaseOrderItem> Items { get; set; } = new();
}
