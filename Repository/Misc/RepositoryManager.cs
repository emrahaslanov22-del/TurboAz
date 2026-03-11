using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Repository.Konkret;

namespace TurboAzApp.Repository.Misc
{
    internal class RepositoryManager
    {
        public BrandRepositroy BrandRepo { get; }
        public ModelRepository ModelRepo { get; }
        public CityRepositroy CityRepo { get; }
        public BanTypeRepositroy BanTypeRepo { get; }
        public FuelTypeRepositroy FuelRepo { get; }
        public TransmissionRepostiroy TransRepo { get; }

        public RepositoryManager(TurboDbContext context)
        {
            BrandRepo = new BrandRepositroy(context);
            ModelRepo = new ModelRepository(context);
            CityRepo = new CityRepositroy(context);
            BanTypeRepo = new BanTypeRepositroy(context);
            FuelRepo = new FuelTypeRepositroy(context);
            TransRepo = new TransmissionRepostiroy(context);
        }
    }
}
