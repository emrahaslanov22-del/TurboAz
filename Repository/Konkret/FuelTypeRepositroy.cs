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
    internal class FuelTypeRepositroy : IFuelTypeRepository
    {
        private readonly TurboDbContext _context;

        public FuelTypeRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void Add()
        {
            ConsoleInputAndShow fuelType = new ConsoleInputAndShow(_context);
            FuelType fuel = fuelType.CreateFualTyFromConsole();
            _context.FuelTypes.Add(fuel);
            _context.SaveChanges();
        }

        public ICollection<FuelType> GetFuelTypes()
        {
            var fuelType = _context.FuelTypes.ToList();

            var helper = new ConsoleInputAndShow(_context);
            helper.ShowFuelType(fuelType);

            return fuelType;
        }
    }
}
