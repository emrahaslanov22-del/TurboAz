using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface ICityRepository:IRepository<City>
    {
        IEnumerable<Car> GetCarsByCity(Guid cityId);
    }
}
