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
    internal class TransmissionRepostiroy : ITransmissionRepository
    {
        private readonly TurboDbContext _context;

        public TransmissionRepostiroy(TurboDbContext context)
        {
            _context = context;
        }
        public void Add(Transmission data)
        {
            _context.Transmissions.Add(data);
        }

        public IEnumerable<Transmission> GetAll()
        {
            return _context.Transmissions.ToList();
        }
    }
}
