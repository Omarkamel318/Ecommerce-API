using ECommerce.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Configurations.ProductsConfigurations
{
    internal class DiscountConfigurations : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {
            builder.Property(d => d.Name).HasMaxLength(100);

            builder.Property(d => d.Description).HasMaxLength(1000);

            builder.Property(d => d.Value).HasColumnType("decimal(18,2)");

            builder.Property(d => d.MaxDiscountAmount).HasColumnType("decimal(18,2)");

            builder.Property(d => d.DiscountType).HasConversion<string>().HasMaxLength(50);
        }
    }
}
