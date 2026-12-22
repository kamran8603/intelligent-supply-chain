using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string? Description { get; set; } 
        public int CategoryId { get; set; }
        public string UnitOfMeasurement { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Category Category { get; set; } = null!;

       

    }
    
}
