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
    internal class FuelTypeRepositroy : IFuelTypeRepository
    {
        private readonly TurboDbContext _context;

        public FuelTypeRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void Add(FuelType data)
        {
            _context.FuelTypes.Add(data);
        }

        public IEnumerable<FuelType> GetAll()
        {
            return _context.FuelTypes.ToList();
        }
    }
}
