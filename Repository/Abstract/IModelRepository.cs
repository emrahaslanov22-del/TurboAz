using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Repository.Abstract
{
    internal interface IModelRepository : IRepository<Model>
    {
        public void AddModel();
        public ICollection<Model> GetModels();

    }
}
