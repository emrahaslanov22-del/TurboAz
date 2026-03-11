using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;
using TurboAzApp.Entities.Misc;

namespace TurboAzApp.Entities.Konkret
{
    internal class Feature:BaseId
    {
        public string Name { get; set; } 
        public ICollection<CarFeature> CarFeatures { get; set; } = new List<CarFeature>();
    }
}
