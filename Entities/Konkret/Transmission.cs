using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Konkret
{
    internal class Transmission:BaseId
    {
        public  string Name { get; set; }
        public ICollection<Car> Cars { get; set; } = new List<Car>();

    }
}
