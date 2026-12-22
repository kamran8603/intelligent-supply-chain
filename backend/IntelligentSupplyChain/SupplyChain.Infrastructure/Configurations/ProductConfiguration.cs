using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyChain.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.ProductId);

            builder.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(x => x.SKU)
                .IsRequired(true)
                .HasMaxLength(50);
            builder.HasIndex(x => x.SKU)
                .IsUnique();
            builder.Property(x => x.Description)
                .IsRequired(false)
                .HasMaxLength(500);
            builder.Property(x => x.UnitOfMeasurement)
                .IsRequired(true)
                .HasMaxLength(30);
            builder.Property(x => x.IsActive)
                .IsRequired(true)
                .HasDefaultValue(true);
            builder.Property(x => x.CreatedAt)
                .IsRequired(true);
            builder.Property(x => x.UpdatedAt)
                .IsRequired(false);
        }
    }
}
