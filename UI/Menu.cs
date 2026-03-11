using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Konkret;

namespace TurboAzApp.UI
{
    internal class Menu
    {
        private readonly CarRepositroy _carRepo;
        private readonly Searchbox _searchBox;

        public Menu(CarRepositroy carRepo)
        {
            _carRepo = carRepo;
            _searchBox = new Searchbox();
        }
        private void ShowCars()
        {
            var cars = _carRepo.GetAll();

            ConsoleHelper.ClearAndPause();
            Console.WriteLine("\t\t\t Yeni Elanlar");

            foreach (var car in cars)
            {
                Console.WriteLine($@"
Marka/Model: {car.Brand.Name} {car.Model.Name}
Seher: {car.City.Name}
Il: {car.Year}
Qiymet: {car.Price} AZN
Yanacaq: {car.FuelType.Name}
Suret qutusu: {car.Transmission.Name}
BanType: {car.BanType.Name}
");
            }

            Console.WriteLine("0 -> Esas menyuya qayit");
            Console.ReadLine();
        }
        public void AppStarter()
        {

            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($@"
WWW.TURBO.AZ");
            Console.ResetColor();

            bool exit = false;
            while (!exit)
            {
                ConsoleHelper.ClearAndPause();
                Console.WriteLine($@"
 Turbo.az Avtombil elan sayitina xosh gelmisiz

 1 -> Yeni elanlara bax 
 2 -> Axtaris Et
 3 -> Avtombil elani ver
 0 -> Cixis et 
");

                Console.Write("Secim edin: ");
                string? choic = Console.ReadLine();
                switch (choic)
                {
                    case "1":
                        ShowCars();
                        break;
                    case "2":
                        ConsoleHelper.ClearAndPause();
                        _searchBox.DetailedSearch();
                        break;
                    case "3":
                        ConsoleHelper.ClearAndPause();
                        _carRepo.Add(new Car());
                        break;
                    case "0":
                        ConsoleHelper.ClearAndPause();
                        exit = true;
                        ConsoleHelper.WriteSuccess("Programdan uqurla cixis edildi...");
                        break;
                    default:
                        ConsoleHelper.ClearAndPause();
                        ConsoleHelper.WriteError("Secim duzgun deyil");
                        break;

                }
            }
        }
    }
}
