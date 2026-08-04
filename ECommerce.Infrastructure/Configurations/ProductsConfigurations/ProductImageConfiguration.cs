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
    internal class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.Property(pi => pi.ImageUrl).HasMaxLength(500);

            builder.HasOne(pi=>pi.ProductColor)
                .WithMany(pc=>pc.Images)
                .HasForeignKey(pi=>pi.ProductColorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
