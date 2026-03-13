using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface ITransmissionRepository : IRepository<Transmission>
    {
        public void AddTransmission();
        public ICollection<Transmission> GetTransmissions();

    }
}
