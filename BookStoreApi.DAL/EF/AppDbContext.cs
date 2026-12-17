using BookStoreApi.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApi.DAL.EF
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ===== ADMIN (Eassie) =====
        public DbSet<User> Users { get; set; }
        public DbSet<Catagory> Categories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // ===== MANAGER: add your DbSets below =====


        // ===== SALES EXECUTIVE: add your DbSets below =====

    }
}
