using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Abstract;

namespace TurboAzApp.Repository.Konkret
{
    internal class CarRepositroy : ICarRepository
    {
        private readonly TurboDbContext _context;
        private readonly User _admin;

        private readonly IBrandRepository _brandRepo;
        private readonly IModelRepository _modelRepo;
        private readonly ICityRepository _cityRepo;
        private readonly IBanTypeRepository _banTypeRepo;
        private readonly IFuelTypeRepository _fuelTypeRepo;
        private readonly ITransmissionRepository _transRepo;

        public CarRepositroy
            (
             TurboDbContext context,
             User admin,
             IBrandRepository brandRepo,
             IModelRepository modelRepo,
             ICityRepository cityRepo,
             IBanTypeRepository banTypeRepo,
             IFuelTypeRepository fuelTypeRepo,
             ITransmissionRepository transRepo
            )
        {
            _context = context;
            _admin = admin;
            _brandRepo = brandRepo;
            _modelRepo = modelRepo;
            _cityRepo = cityRepo;
            _banTypeRepo = banTypeRepo;
            _fuelTypeRepo = fuelTypeRepo;
            _transRepo = transRepo;
        }


        public void Add(Car entity)
        {
            ConsoleHelper.ClearAndPause();

            var brands = _brandRepo.GetAll().ToList();
            var selectedBrand = ConsoleHelper.SelectFromList(brands, x => x.Name, "Marka secin ");

            var models = _modelRepo.GetAll()
                .Where(m => m.BrandId == selectedBrand.Id)
                .ToList();
            var selectedModel = ConsoleHelper.SelectFromList(models, x => x.Name, "Model secin ");

            var cities = _cityRepo.GetAll().ToList();
            var selectedCity = ConsoleHelper.SelectFromList(cities, x => x.Name, "Seher secin ");

            var banTypes = _banTypeRepo.GetAll().ToList();
            var selectedBan = ConsoleHelper.SelectFromList(banTypes, x => x.Name, "Ban novunu secin ");

            var fuels = _fuelTypeRepo.GetAll().ToList();
            var selectedFuel = ConsoleHelper.SelectFromList(fuels, x => x.Name, "Yanacaq novunu secin ");

            var trans = _transRepo.GetAll().ToList();
            var selectedTrans = ConsoleHelper.SelectFromList(trans, x => x.Name, "Suretler qutu novun secin ");

            int year = ConsoleHelper.ReadNumber("Buraxilis ili daxil edin ");
            decimal price = ConsoleHelper.ReadDecimal("Qiymeti daxil edin ");
            double engine = ConsoleHelper.ReadDouble("Motor hecmini daxil edin ");
            int hp = ConsoleHelper.ReadNumber("At gucunu daxil edin ");
            int mileage = ConsoleHelper.ReadNumber("Yurus daxil edin ");
            string color = ConsoleHelper.ReadString("Reng daxil edin ");


            var car = new Car
            {
                BrandId = selectedBrand.Id,
                ModelId = selectedModel.Id,
                CityId = selectedCity.Id,
                BanTypeId = selectedBan.Id,
                FuelTypeId = selectedFuel.Id,
                TransmissionId = selectedTrans.Id,
                UserId = _admin.Id,
                User = _admin,
                Year = year,
                Price = price,
                EngineVolume = engine,
                HorsePower = hp,
                Mileage = mileage,
                Color = color
            };

            _context.Cars.Add(car);
            _context.SaveChanges();
            ConsoleHelper.WriteSuccess("Yeni elan elave edildi");

        }

        public IEnumerable<Car> GetAll()
        {
            return _context.Cars
         .Include(c => c.Brand)
         .Include(c => c.Model)
         .Include(c => c.City)
         .Include(c => c.BanType)
         .Include(c => c.FuelType)
         .Include(c => c.Transmission)
         .Include(c => c.User)
         .ToList();
        }
    }
}
