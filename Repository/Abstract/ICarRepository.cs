using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface ICarRepository:IRepository<Car>
    {
        public void AddCar();
        public ICollection<Car> GetCars();
        public ICollection<Car> GetByCar();
    }
}
