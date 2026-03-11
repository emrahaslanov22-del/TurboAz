using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Misc;

namespace TurboAzApp.Mapping
{
    internal class CarFeatureMapping : IEntityTypeConfiguration<CarFeature>
    {
        public void Configure(EntityTypeBuilder<CarFeature> builder)
        {
          
            builder.HasKey(cf => new { cf.CarId, cf.FeatureId });

            builder.HasOne(cf => cf.Car)
                   .WithMany(c => c.CarFeatures)
                   .HasForeignKey(cf => cf.CarId)
                   .IsRequired();

            builder.HasOne(cf => cf.Feature)
                   .WithMany(f => f.CarFeatures)
                   .HasForeignKey(cf => cf.FeatureId)
                   .IsRequired();
        }
    }
}
