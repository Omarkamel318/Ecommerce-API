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
    internal class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasQueryFilter(p => p.IsActive); 

            builder.Property(p => p.Name).HasMaxLength(200);

            builder.Property(p => p.Description).HasMaxLength(2000);

            builder.Property(p=>p.Price).HasColumnType("decimal(18,2)");

            builder.HasOne(p=>p.Discount)
                .WithMany(d=>d.Products)
                .HasForeignKey(p => p.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(p=>p.ProductColors)
                .WithOne()
                .HasForeignKey(pc => pc.productId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p=>p.Gender)
                .WithMany(gc=>gc.Products)
                .HasForeignKey(p => p.GenderId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            builder.HasOne(p => p.Category)
                .WithMany(gc => gc.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(true);

            builder.HasQueryFilter(p => p.IsActive == true);


        }
    }
}
