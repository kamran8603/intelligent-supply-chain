using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Application.DTOs.Category
{
    public class CreateCategoryDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
