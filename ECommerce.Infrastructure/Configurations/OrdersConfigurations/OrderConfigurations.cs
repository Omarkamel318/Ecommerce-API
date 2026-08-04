using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Configurations.OrdersConfigurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.State).HasConversion<string>().HasMaxLength(20);

            builder.Property(o=>o.FName).HasMaxLength(50);

            builder.Property(o=>o.LName).HasMaxLength(50);

            builder.Property(o=>o.ShippingPhoneNumber).HasMaxLength(15);

            builder.Property(o=>o.ShippingCity).HasMaxLength(30);

            builder.Property(o=>o.ShippingAdress).HasMaxLength(50);

            builder.Property(o=>o.ShippingCountry).HasMaxLength(30);

            builder.HasMany(o=>o.Items).WithOne(oi=>oi.Order).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
