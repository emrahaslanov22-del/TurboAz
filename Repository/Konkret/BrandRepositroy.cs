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
    internal class BrandRepositroy : IBrandRepository
    {
        private readonly TurboDbContext _context;

        public BrandRepositroy(TurboDbContext context)
        {
            _context = context;
        }

        public void Add(Brand data)
        {
            _context.Brands.Add(data);
            _context.SaveChanges();
        }

        public IEnumerable<Brand> GetAll()
        {
            return _context.Brands.ToList(); 
        }
    }
}
