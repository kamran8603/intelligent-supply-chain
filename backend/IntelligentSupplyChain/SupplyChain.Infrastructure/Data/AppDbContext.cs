using Microsoft.EntityFrameworkCore;
using SupplyChain.Domain.Entities;
using SupplyChain.Infrastructure.Configurations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Infrastructure.Data
{
    public class AppDbContext:DbContext
    {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
          
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
        }
    }
}
