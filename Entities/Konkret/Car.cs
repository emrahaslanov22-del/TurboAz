using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;
using TurboAzApp.Entities.Misc;

namespace TurboAzApp.Entities.Konkret
{
    internal class Car:BaseId
    {
        public  int Year { get; set; }
        public  decimal Price { get; set; }
        public double EngineVolume { get; set; }
        public  int HorsePower { get; set; }
        public  string? Color { get; set; }
        public  int Mileage { get; set; }
        public Guid BanTypeId { get; set; }   
        public virtual BanType BanType { get; set; }
        public  Guid FuelTypeId { get; set; }
        public  virtual FuelType FuelType { get; set; }
        public  Guid TransmissionId { get; set; }
        public  virtual Transmission Transmission { get; set; }
        public List<CarFeature> CarFeatures { get; set; } = new List<CarFeature>();
        public  Guid UserId { get; set; }
        public  virtual User User { get; set; }
        public  Guid BrandId { get; set; }
        public  virtual Brand Brand { get; set; }
        public Guid CityId { get; set; }
        public virtual City City { get; set; }
        public  Guid ModelId { get; set; }
        public virtual Model Model { get; set; }
    }
}
