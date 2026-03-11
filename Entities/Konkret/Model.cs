using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Konkret
{
    internal class Model:BaseId
    {
        public string Name { get; set; }
        public  Guid BrandId { get; set; }
        public  virtual Brand Brand { get; set; }
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
