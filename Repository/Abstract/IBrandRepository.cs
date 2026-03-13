using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface IBrandRepository:IRepository<Brand>
    {
        public void AddBrand();
        public ICollection<Brand> GetBrands();

        public ICollection<Brand> GetByBrand();
    
    }
}
