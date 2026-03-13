using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface IFuelTypeRepository:IRepository<FuelType>
    {
        public void Add();
        ICollection<FuelType> GetFuelTypes();
    }
}
