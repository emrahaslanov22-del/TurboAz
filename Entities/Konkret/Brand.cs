using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Konkret
{
    internal class Brand:BaseId
    {
        public string Name { get; set; }        
        public string CountryOfIssue { get; set; }    
        public ICollection<Model> Models { get; set; } = new List<Model>(); 
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
