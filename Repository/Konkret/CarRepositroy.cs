using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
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

        public CarRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void AddCar()
        {
            CarHelper carInput = new CarHelper(_context);
            Car car = carInput.CreateCarFromConsole();
            _context.Cars.Add(car);
            _context.SaveChanges();
        }

        public ICollection<Car> GetByCar()
        {
            string color = ConsoleHelper.ReadString("Rengi daxil edin");

            if (string.IsNullOrWhiteSpace(color))
            {
                Console.WriteLine("Reng adi bos ola bilmez");
                return new List<Car>();
            }

            var cars = _context.Cars
                .Where(c => c.Color.ToLower()
                .Contains(color.ToLower()))
                .Select(c => new Car
                {
                    Id = c.Id,
                    Year = c.Year,
                    Price = c.Price,
                    EngineVolume = c.EngineVolume,
                    HorsePower = c.HorsePower,
                    Color = c.Color,
                    Mileage = c.Mileage,

                    Brand = new Brand
                    {
                        Id = c.Brand.Id,
                        Name = c.Brand.Name
                    },

                    Model = new Model
                    {
                        Id = c.Model.Id,
                        Name = c.Model.Name
                    },

                    City = new City
                    {
                        Id = c.City.Id,
                        Name = c.City.Name
                    },

                    BanType = new BanType
                    {
                        Id = c.BanType.Id,
                        Name = c.BanType.Name
                    },

                    FuelType = new FuelType
                    {
                        Id = c.FuelType.Id,
                        Name = c.FuelType.Name
                    },

                    User = new User
                    {
                        Id = c.User.Id,
                        Username = c.User.Username,
                        Phone = c.User.Phone
                    }
                })
                .ToList();

            var helper = new SearchShow();
            helper.SearchCarsByColor(cars);

            return cars;
        }
        public ICollection<Car> GetCars()
        {
            var cars = _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.Model)
                .Include(c => c.City)
                .Include(c => c.User)
                .ToList();

            var helper = new CarHelper(_context);
            helper.ShowCars(cars);

            return cars;
        }
    }
}
