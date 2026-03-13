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
    internal class BanTypeRepositroy : IBanTypeRepository
    {
        private readonly TurboDbContext _context;

        public BanTypeRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void Add()
        {
            ConsoleInputAndShow banInput = new ConsoleInputAndShow(_context);
            BanType banType = banInput.CreateBanTyFromConsole();
            _context.BanTypes.Add(banType);
            _context.SaveChanges();
        }

        public ICollection<BanType> GetBanTypes()
        {
            var banType = _context.BanTypes.ToList();
            var helper = new ConsoleInputAndShow(_context);
            helper.ShowbanType(banType);
            return banType;
        }
    }
}
