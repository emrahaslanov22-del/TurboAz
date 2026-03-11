using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Entities.Misc;
using TurboAzApp.Mapping;

namespace TurboAzApp.DataAcsess
{
    internal class TurboDbContext : DbContext
    {
        public DbSet<BanType> BanTypes { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<CarFeature> carFeatures { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<FuelType> FuelTypes { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<Transmission> Transmissions { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer
                (
               "Data Source=(localdb)\\MSSQLLocalDB;Database=TurboDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
           );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CarMapping());
            modelBuilder.ApplyConfiguration(new BrandMapping());
            modelBuilder.ApplyConfiguration(new ModelMapping());
            modelBuilder.ApplyConfiguration(new UserMapping());
            modelBuilder.ApplyConfiguration(new CityMapping());
            modelBuilder.ApplyConfiguration(new BanTypeMapping());
            modelBuilder.ApplyConfiguration(new FuelTypeMapping());
            modelBuilder.ApplyConfiguration(new TransmissionMapping());
            modelBuilder.ApplyConfiguration(new FeatureMapping());
            modelBuilder.ApplyConfiguration(new CarFeatureMapping());
        }
    }
}
