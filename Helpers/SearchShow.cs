using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Repository.Abstract;
using TurboAzApp.Repository.Konkret;

namespace TurboAzApp.Helpers
{

    internal class SearchShow
    {
        public void SearchCarsByBrand(ICollection<Brand> brands)
        {
            if (brands == null || !brands.Any() || brands.All(b => b.Cars.Count == 0))
            {
                ConsoleHelper.WriteError("Marka uzre Elan tapilmadi");
                return;
            }

            foreach (var brand in brands)
            {
                ConsoleHelper.WriteSuccess($"Marka: {brand.Name}");
                foreach (var car in brand.Cars)
                {
                    Console.WriteLine($@"
Model: {car.Model.Name}
Seher: {car.City.Name}
Buraxilis ili: {car.Year}
Ban novu: {car.BanType.Name}
Yanacaq novu: {car.BanType.Name}
Elan sahibi: {car.User.Username}
Elaqe: {car.User.Phone}");
                }
            }
        }

        public void SearchCarsByColor(ICollection<Car> cars)
        {
            if (cars == null || !cars.Any() || cars.All(c => string.IsNullOrWhiteSpace(c.Color)))
            {
                ConsoleHelper.WriteError("Reng uzre Elan tapilmadi");
                return;
            }

            foreach (var car in cars)
            {
                Console.WriteLine($@"
Marka: {car.Brand?.Name}
Model: {car.Model?.Name}
Reng: {car.Color}
Seher: {car.City?.Name}
Buraxlis ili: {car.Year}
Ban novu: {car.BanType?.Name}
Yanacaq novu: {car.FuelType?.Name}
Elan sahibi: {car.User?.Username}
Elaqe: {car.User?.Phone}");
            }
        }

        public void SearchCarsByCity(ICollection<City> cities)
        {
            if (cities == null || !cities.Any())
            {
                ConsoleHelper.WriteError("Reng uzre Elan tapilmadi");
                return;
            }

            foreach (var city in cities)
            {
                ConsoleHelper.WriteSuccess($"Seher: {city.Name}");
                foreach (var car in city.Cars)
                {
                    Console.WriteLine($@"
Marka: {car.Brand.Name}
Model: {car.Model.Name}
Buraxilis ili: {car.Year}
Ban novu: {car.BanType.Name}
Yanacaq novu: {car.BanType.Name}
Elan sahibi: {car.User.Username}
Elaqe: {car.User.Phone}");
                }
            }
        }
    }
}

