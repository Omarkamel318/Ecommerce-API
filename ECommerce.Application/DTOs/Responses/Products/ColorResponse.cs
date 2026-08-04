using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Products
{
    public class ColorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Hexcode { get; set; } = string.Empty;
    }
}
