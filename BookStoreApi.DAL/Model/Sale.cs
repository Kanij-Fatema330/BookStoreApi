using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.DAL.Model;

public class Sale
{
    [Key]
    public Guid SaleId { get; set; }

    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    // Set from JWT (ClaimTypes.NameIdentifier), never from request body
    public Guid SoldByUserId { get; set; }

    public DateTime SaleDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Completed"; // Completed, Cancelled

    public List<SaleItem> Items { get; set; } = new();
}
