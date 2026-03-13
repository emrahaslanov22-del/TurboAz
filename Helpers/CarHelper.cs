using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Helpers
{
    internal class CarHelper
    {
        private readonly TurboDbContext _context;
        public CarHelper(TurboDbContext context)
        {
            _context = context;
        }

        public Car CreateCarFromConsole()
        {
            Console.WriteLine("\t\t\tYeni elan yarat");

            string username = ConsoleHelper.ReadString("Ad");
            string phone = ConsoleHelper.ReadPhone("Telefon");
            string email = ConsoleHelper.ReadEmail("Email");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                Phone = phone,
                Email = email
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var brands = _context.Brands.ToList();
            if (!brands.Any())
            {
                ConsoleHelper.WriteError("Marka tapilmadi");
                return null;
            }

            Console.WriteLine("Markalar");
            int count = 0;
            foreach (var b in brands)
                Console.WriteLine($"{++count}. {b.Name}");

            int selectedBrandIndex;
            while (true)
            {
                selectedBrandIndex = ConsoleHelper.ReadNumber("Marka no secin");
                if (selectedBrandIndex >= 1 && selectedBrandIndex <= brands.Count)
                    break;
                ConsoleHelper.WriteError("No duzgun daxil edilmeyib");
            }
            var selectedBrand = brands[selectedBrandIndex - 1];


            var models = _context.Models.Where(m => m.BrandId == selectedBrand.Id).ToList();
            if (!models.Any())
            {
                ConsoleHelper.WriteError("Secilmis marka uzre Model tapilmadi");
                return null;
            }

            Console.WriteLine("Movcud modeller");
            count = 0;
            foreach (var m in models)
                Console.WriteLine($"{++count}. {m.Name}");

            int selectedModelIndex;
            while (true)
            {
                selectedModelIndex = ConsoleHelper.ReadNumber("Model no secin");
                if (selectedModelIndex >= 1 && selectedModelIndex <= models.Count)
                    break;
                ConsoleHelper.WriteError("No duzgun daxil edilmeyib");
            }
            var selectedModel = models[selectedModelIndex - 1];


            var banTypes = _context.BanTypes.ToList();
            if (!banTypes.Any())
            {
                ConsoleHelper.WriteError("Ban novu tapilmadi");
                return null;
            }
            Console.WriteLine("Ban novleri");
            count = 0;
            foreach (var b in banTypes)
                Console.WriteLine($"{++count}. {b.Name}");

            int selectedBanTypeIndex;
            while (true)
            {
                selectedBanTypeIndex = ConsoleHelper.ReadNumber("Ban novu secin");
                if (selectedBanTypeIndex >= 1 && selectedBanTypeIndex <= banTypes.Count)
                    break;
                ConsoleHelper.WriteError("No duzgun daxil edilmeyib");
            }
            var selectedBanType = banTypes[selectedBanTypeIndex - 1];

            var fuelTypes = _context.FuelTypes.ToList();
            if (!fuelTypes.Any())
            {
                ConsoleHelper.WriteError("Yanacaq novu tapilmadi");
                return null;
            }
            Console.WriteLine("Yanacaq novleri");
            count = 0;
            foreach (var f in fuelTypes)
                Console.WriteLine($"{++count}. {f.Name}");

            int selectedFuelTypeIndex;
            while (true)
            {
                selectedFuelTypeIndex = ConsoleHelper.ReadNumber("Yanacaq novu secin");
                if (selectedFuelTypeIndex >= 1 && selectedFuelTypeIndex <= fuelTypes.Count)
                    break;
                ConsoleHelper.WriteError("No duzgun daxil edilmeyib");
            }
            var selectedFuelType = fuelTypes[selectedFuelTypeIndex - 1];


            var transmissions = _context.Transmissions.ToList();
            if (!transmissions.Any())
            {
                ConsoleHelper.WriteError("Oturucu qutu növü tapilmadi");
                return null;
            }
            Console.WriteLine("Oturucu qutu novleri");
            count = 0;
            foreach (var t in transmissions)
                Console.WriteLine($"{++count}. {t.Name}");

            int selectedTransmissionIndex;
            while (true)
            {
                selectedTransmissionIndex = ConsoleHelper.ReadNumber("Oturucu qutu novu secin");
                if (selectedTransmissionIndex >= 1 && selectedTransmissionIndex <= transmissions.Count)
                    break;
                ConsoleHelper.WriteError("No duzgun daxil edilmeyib");
            }
            var selectedTransmission = transmissions[selectedTransmissionIndex - 1];

            var cities = _context.Cities.ToList();
            if (!cities.Any())
            {
                ConsoleHelper.WriteError("Seher tapilmadi");
                return null;
            }
            Console.WriteLine("Seherler");
            count = 0;
            foreach (var c in cities)
                Console.WriteLine($"{++count}. {c.Name}");

            int selectedCityIndex;
            while (true)
            {
                selectedCityIndex = ConsoleHelper.ReadNumber("Seher secin");
                if (selectedCityIndex >= 1 && selectedCityIndex <= cities.Count)
                    break;
                ConsoleHelper.WriteError("No duzgun daxil edilmeyib");
            }
            var selectedCity = cities[selectedCityIndex - 1];


            int year = ConsoleHelper.ReadNumber("Il");
            decimal price = ConsoleHelper.ReadDecimal("Qiymet");
            double engineVolume = ConsoleHelper.ReadDouble("Muherrik hecimi");
            int horsePower = ConsoleHelper.ReadNumber("At gucu");
            string color = ConsoleHelper.ReadString("Reng");
            int mileage = ConsoleHelper.ReadNumber("Yurus");

            var car = new Car
            {
                Id = Guid.NewGuid(),
                Year = year,
                Price = price,
                EngineVolume = engineVolume,
                HorsePower = horsePower,
                Color = color,
                Mileage = mileage,
                BrandId = selectedBrand.Id,
                ModelId = selectedModel.Id,
                BanTypeId = selectedBanType.Id,
                FuelTypeId = selectedFuelType.Id,
                TransmissionId = selectedTransmission.Id,
                CityId = selectedCity.Id,
                UserId = user.Id
            };

            ConsoleHelper.WriteSuccess("Avtomobil uqurla elave edildi");

            return car;
        }

        public void ShowCars(ICollection<Car> cars)
        {
            if (cars == null || cars.Count == 0)
            {
                ConsoleHelper.WriteError("Elanlar bolmesi bosdur");
                return;
            }

            Console.WriteLine("Movcud Elanlar");
            foreach (var car in cars)
            {

                var brand = car.Brand?.Name ?? "Namelum";
                var model = car.Model?.Name ?? "Namelum";
                var city = car.City?.Name ?? "Namelum";
                var user = car.User?.Username ?? "Namelum";
                var phone = car.User?.Phone ?? "Namelum";
                Console.WriteLine(@$"
Marka: {brand} 
Model: {model}  
Il: {car.Year} 
Reng: {car.Color} 
Qiymet: {car.Price} 
Seher: {city}
Elan sahibi: {user}
Elaqe: {phone}");
            }
        }
    }
}
