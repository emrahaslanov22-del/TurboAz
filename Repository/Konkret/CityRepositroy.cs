using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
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
        public void Add(City data)
        {
            _context.Cities.Add(data);
            _context.SaveChanges();
        }

        public IEnumerable<City> GetAll()
        {
            return _context.Cities.ToList();
        }

        public IEnumerable<Car> GetCarsByCity(Guid cityId)
        {
            return _context.Cars
                .Where(c => c.CityId == cityId)
                .ToList();
        }
    }
}
