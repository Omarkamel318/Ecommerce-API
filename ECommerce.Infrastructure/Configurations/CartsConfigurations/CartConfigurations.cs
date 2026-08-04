using ECommerce.Domain.Carts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Configurations.CartsConfigurations
{
    public class CartConfigurations : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.Property(c=>c.GuestId).HasMaxLength(36);

            builder.HasMany(c=>c.Items).WithOne(ci=>ci.Cart).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
