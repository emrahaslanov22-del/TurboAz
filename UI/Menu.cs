using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Konkret;

namespace TurboAzApp.UI
{
    internal class Menu
    {
        private readonly TurboDbContext _context;
        public Menu(TurboDbContext context)
        {
            _context = context;
        }

        public void AppStarter()
        {
            CarRepositroy c = new CarRepositroy(_context);
            SearchMenu sb = new SearchMenu(_context);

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
                        ConsoleHelper.ClearAndPause();
                        c.GetCars();
                        ConsoleHelper.BackMenu();
                        break;
                    case "2":
                        ConsoleHelper.ClearAndPause();
                        sb.DetailedSearch();
                        break;
                    case "3":
                        ConsoleHelper.ClearAndPause();
                        c.AddCar();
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
