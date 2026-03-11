using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Abstract;

namespace TurboAzApp.Entities.Konkret
{
    internal class User:BaseId
    {
        public  string Username { get; set; }
        public  string Phone { get; set; }
        public  string Email { get; set; }
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
