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
    internal class BrandRepositroy : IBrandRepository
    {
        private readonly TurboDbContext _context;

        public BrandRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void AddBrand()
        {
            ConsoleInputAndShow BrandInput = new ConsoleInputAndShow(_context);
            Brand brand = BrandInput.CreateBrandFromConsole();
            _context.Brands.Add(brand);
            _context.SaveChanges();
        }

        public ICollection<Brand> GetBrands()
        {
            var brands = _context.Brands.ToList();

            var helper = new ConsoleInputAndShow(_context);
            helper.ShowBrand(brands);

            return brands;
        }

        public ICollection<Brand> GetByBrand()
        {
            string value = ConsoleHelper.ReadString("Marka adin daxil edin");

            if (string.IsNullOrWhiteSpace(value))
            {
                ConsoleHelper.WriteError("Marka adi bos ola bilmez");
                return new List<Brand>();
            }

            var brands = _context.Brands
                .Where(b => b.Name
                .ToLower()
                .Contains(value.ToLower()))
                .Select(b => new Brand
                {
                    Id = b.Id,
                    Name = b.Name,
                    Cars = b.Cars
                        .Where(c => c.Brand != null && c.Model != null && c.User != null && c.BanType != null && c.City != null)
                        .Select(c => new Car
                        {
                            Brand = new Brand { Id = b.Id, Name = b.Name },
                            Model = new Model { Id = c.Model.Id, Name = c.Model.Name },
                            Year = c.Year,
                            BanType = new BanType { Id = c.BanType.Id, Name = c.BanType.Name },
                            User = new User { Id = c.User.Id, Username = c.User.Username, Phone = c.User.Phone },
                            City = new City { Id = c.City.Id, Name = c.City.Name }
                        })
                        .ToList()
                })
                .ToList();

            var helper = new SearchShow();
            helper.SearchCarsByBrand(brands);

            return brands;
        }

    }
}
