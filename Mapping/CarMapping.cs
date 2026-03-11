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
    internal class CarMapping : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(y => y.Year)
                .IsRequired();

            builder.Property(p => p.Price)
                .IsRequired();

            builder.Property(e => e.EngineVolume)
                .IsRequired();

            builder.Property(h => h.HorsePower)
                .IsRequired();

            builder.Property(c => c.Color)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(m => m.Mileage)
                .IsRequired();

            builder.HasOne(b => b.BanType)
                 .WithMany(c => c.Cars)
                 .HasForeignKey(b => b.BanTypeId)
                 .OnDelete(DeleteBehavior.Restrict)
                 .IsRequired();

            builder.HasOne(f => f.FuelType)
                .WithMany(b => b.Cars)
                .HasForeignKey(f => f.FuelTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(t => t.Transmission)
                .WithMany(c => c.Cars)
                .HasForeignKey(t => t.TransmissionId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(u => u.User)
                .WithMany(c => c.Cars)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder.HasOne(b => b.Brand)
                .WithMany(c => c.Cars)
                .HasForeignKey(b => b.BrandId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder.HasOne(c => c.City)
                .WithMany(c => c.Cars)
                .HasForeignKey(c => c.CityId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(m => m.Model)
                .WithMany(mc => mc.Cars)
                .HasForeignKey(m => m.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasMany(c => c.CarFeatures)
                .WithOne(cf => cf.Car)
                .HasForeignKey(cf => cf.CarId);
        }
    }
}
