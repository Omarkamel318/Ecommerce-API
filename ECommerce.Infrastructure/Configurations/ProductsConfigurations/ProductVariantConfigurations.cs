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
    internal class ProductVariantConfigurations : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.Property(pv => pv.StockQty).HasDefaultValue(0);

            builder.HasIndex(pv => new { pv.ProductColorId, pv.SizeId }).IsUnique();

            builder.HasOne(pv=>pv.Size)
                .WithMany()
                .HasForeignKey(pv => pv.SizeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pv => pv.ProductColor)
                .WithMany(pc=>pc.ProductVariants)
                .HasForeignKey(pv => pv.ProductColorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
