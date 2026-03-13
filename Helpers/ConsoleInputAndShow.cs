using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Repository.Abstract;
using TurboAzApp.Repository.Konkret;

namespace TurboAzApp.Helpers
{
    internal class ConsoleInputAndShow
    {
        private readonly TurboDbContext _context;

        public ConsoleInputAndShow(TurboDbContext context)
        {
            _context = context;
        }

        public Brand CreateBrandFromConsole()
        {
            string name = ConsoleHelper.ReadString("Marka adi");
            string contry = ConsoleHelper.ReadString("Istehsalci Olke");

            ConsoleHelper.ClearAndPause();
            ConsoleHelper.WriteSuccess("Yeni Brend Db de uqurla yaradildi...");
            return new Brand
            {
                Name = name,
                CountryOfIssue = contry,
            };
        }

        public City CreateCityFromConsole()
        {
            
            string city = ConsoleHelper.ReadString("Seher");

            ConsoleHelper.ClearAndPause();
            ConsoleHelper.WriteSuccess("Seher Db de uqurla yaradildi...");
            return new City
            {
                Name = city,
            };
        }
        public FuelType CreateFualTyFromConsole()
        {
            string value = ConsoleHelper.ReadString("Yanacaq novu");

            ConsoleHelper.ClearAndPause();
            ConsoleHelper.WriteSuccess("Yanacaq novu uqurla db-e elave olundu");

            return new FuelType
            {
                Name = value
            };
        }

        public BanType CreateBanTyFromConsole()
        {
            string value = ConsoleHelper.ReadString("Ban novu");

            ConsoleHelper.ClearAndPause();
            ConsoleHelper.WriteSuccess("Ban novu uqurla db-e elave olundu");

            return new BanType
            {
                Name = value
            };
        }

        public Transmission CreateTransmissionFromConsole()
        {
            string value = ConsoleHelper.ReadString("Oturuculer qutu novu");

            ConsoleHelper.ClearAndPause();
            ConsoleHelper.WriteSuccess("Oturuculer qutusu uqurla db-e elave olundu");

            return new Transmission
            {
                Name = value
            };
        }

        public Model CreateModelFromConsole()
        {
            var brands = _context.Brands.ToList();

            if (!brands.Any())
            {
                ConsoleHelper.WriteError("Database de Marka tapilmadi");
                return null;
            }

            Console.WriteLine("Markalar");
            Console.WriteLine();
            int count = 0;
            foreach (var b in brands)
            {
                Console.WriteLine($"{++count}. {b.Name}");
            }

            int selectedIndex;
            while (true)
            {
                selectedIndex = ConsoleHelper.ReadNumber("Elave etmek istediyiniz Model ucun Marka secin");
                if (selectedIndex >= 1 && selectedIndex <= brands.Count)
                    break;
                ConsoleHelper.WriteError("Marka nomresi duzgun daxil edilmeyib");
            }

            ConsoleHelper.ClearAndPause();

            string modelName = ConsoleHelper.ReadStringNumber("Model adını daxil edin: ");

            var model = new Model
            {
                Name = modelName,
                BrandId = brands[selectedIndex - 1].Id
            };

            ConsoleHelper.WriteSuccess($"Yeni Model elave edildi..");

            return model;
        }

        public void ShowBrand(ICollection<Brand> brands)
        {

            if (brands.Count == 0)
            {
                ConsoleHelper.WriteError("Brend tapilmadi ");
                return;
            }

            foreach (var b in brands)
            {
                Console.WriteLine(b.Name);
            }
        }

        public void ShowCity(ICollection<City> cities)
        {

            if (cities.Count == 0)
            {
                ConsoleHelper.WriteError("Seher tapilmadi ");
                return;
            }

            foreach (var b in cities)
            {
                Console.WriteLine(b.Name);
            }
        }

        public void ShowTransmission(ICollection<Transmission> tms)
        {

            if (tms.Count == 0)
            {
                ConsoleHelper.WriteError("Oturuculer qutusu tapilmadi");
                return;
            }

            foreach (var b in tms)
            {
                Console.WriteLine(b.Name);
            }
        }

        public void ShowModel(ICollection<Model> models)
        {
            if (models.Count == 0)
            {
                Console.WriteLine("Model tapilmadi ");
                return;
            }
            foreach (var m in models)
            {
                Console.WriteLine(m.Name);
            }
        }

        public void ShowFuelType(ICollection<FuelType> fuelTypes)
        {

            if (fuelTypes.Count == 0)
            {
                ConsoleHelper.WriteError("Yanacaq novu tapilmadi");
                return;
            }

            foreach (var b in fuelTypes)
            {
                Console.WriteLine(b.Name);
            }
        }

        public void ShowbanType(ICollection<BanType> banTypes)
        {

            if (banTypes.Count == 0)
            {
                ConsoleHelper.WriteError("Ban novu tapilmadi");
                return;
            }

            foreach (var b in banTypes)
            {
                Console.WriteLine(b.Name);
            }
        }

    }
}
