using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Products
{
    public class ProductVariantResponse
    {
        public int SizeId { get; set; }
        public string SizeName { get; set; } = string.Empty;
        public int StockQty { get; set; }
        public int SortOrder { get; set; }
    }
}
