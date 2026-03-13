using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface ICityRepository : IRepository<City>
    {
        public void AddCity();
        public ICollection<City> GetCities();
        public ICollection<City> GetByCity();

    }
}
