using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyChain.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Infrastructure.Configurations
{
    public class CategoryConfiguration:IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.Description)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.ToTable("Categories");

            builder.HasKey(x => x.CategoryId);
            

            builder.Property(x => x.CategoryName)
                .HasMaxLength(100)
                .IsRequired(true);

            builder.HasIndex(x => x.CategoryName)
                .IsUnique();
            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);
            builder.Property(x => x.CreatedAt)
                .IsRequired(true);
            builder.Property(x => x.UpdatedAt)
                .IsRequired(false);

            builder.HasMany(x => x.Products)
                 .WithOne(x => x.Category)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
