using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ===== ADMIN (Eassie) =====
        public DbSet<User> Users { get; set; }
        public DbSet<Catagory> Categories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // ===== MANAGER: add your DbSets below =====
        public DbSet<Book> Books { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        // ===== SALES EXECUTIVE: add your DbSets below =====
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }

    }
}
