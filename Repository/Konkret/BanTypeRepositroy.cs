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
    internal class BanTypeRepositroy : IBanTypeRepository
    {
        private readonly TurboDbContext _context;

        public BanTypeRepositroy(TurboDbContext context)
        {
            _context = context;
        }
        public void Add(BanType data)
        {
            _context.BanTypes.Add(data);
            _context.SaveChanges();
        }

        public IEnumerable<BanType> GetAll()
        {
            return _context.BanTypes.ToList();
        }
    }
}
