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
    internal class ModelRepository : IModelRepository
    {
        private readonly TurboDbContext _context;

        public ModelRepository(TurboDbContext context)
        {
            _context = context;
        }
        public void Add(Model data)
        {
            _context.Models.Add(data);
            _context.SaveChanges();
        }

        public IEnumerable<Model> GetAll()
        {
            return _context.Models.ToList();
        }
    }
}
