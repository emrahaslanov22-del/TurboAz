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
    internal class CityRepositroy : ICityRepository
    {
        private readonly TurboDbContext _context;

        public CityRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void AddCity()
        {
            ConsoleInputAndShow cityInput = new ConsoleInputAndShow(_context);
            City city = cityInput.CreateCityFromConsole();
            _context.Cities.Add(city);
            _context.SaveChanges();
        }

        public ICollection<City> GetByCity()
        {
            string value = ConsoleHelper.ReadString("Seher adi daxil edin");

            if (string.IsNullOrWhiteSpace(value))
            {
                ConsoleHelper.WriteError("Seher adi bos ola bilmez");
                return new List<City>();
            }

            var cities = _context.Cities
                .Where(city => city.Name
                .ToLower()
                .Contains(value.ToLower()))
                .Select(city => new City
                {
                    Id = city.Id,
                    Name = city.Name,
                    Cars = city.Cars
                        .Where(c => c.Brand != null && c.Model != null && c.User != null && c.BanType != null)
                        .Select(c => new Car
                        {
                            Brand = new Brand { Id = c.Brand!.Id, Name = c.Brand!.Name },
                            Model = new Model { Id = c.Model!.Id, Name = c.Model!.Name },
                            Year = c.Year,
                            BanType = new BanType { Id = c.BanType!.Id, Name = c.BanType!.Name },
                            User = new User { Id = c.User!.Id, Username = c.User!.Username, Phone = c.User!.Phone },
                            City = new City { Id = city.Id, Name = city.Name }
                        })
                        .ToList()
                })
                .ToList();

            var helper = new SearchShow();
            helper.SearchCarsByCity(cities);

            return cities;
        }
        public ICollection<City> GetCities()
        {
            var citys = _context.Cities.ToList();

            var helper = new ConsoleInputAndShow(_context);
            helper.ShowCity(citys);

            return citys;
        }

    }
}
