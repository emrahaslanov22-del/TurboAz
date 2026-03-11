using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Mapping
{
    internal class UserMapping : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(25);

            builder.Property(p => p.Phone)
                .IsRequired()
                .HasMaxLength(12);

            builder.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
