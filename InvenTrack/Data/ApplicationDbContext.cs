using InvenTrack.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using InvenTrack.Models;

namespace InvenTrack.Data
{
    public class ApplicationDbContext : DbContext
    {   
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Unit> Units { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product?> Products { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<StakeHolder> StakeHolders { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Opening> Openings { get; set; }
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        
        public DbSet<Damage> Damages { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        
    }
}
