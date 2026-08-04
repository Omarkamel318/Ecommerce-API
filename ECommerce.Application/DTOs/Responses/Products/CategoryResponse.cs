using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Products
{
    public class CategoryResponse 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IReadOnlyList<CategoryResponse> Subcategories { get; set; } = new List<CategoryResponse>();
    }
}
