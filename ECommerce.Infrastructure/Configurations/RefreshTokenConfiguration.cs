using ECommerce.Domain.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(rt => new { rt.Id, rt.UserId });

            builder.Property(rt=>rt.Id).UseIdentityColumn();

            builder.Property(rt => rt.Token).HasColumnType("varchar(104)");
        }
    }
}
