using TurboAzApp.DataAcsess;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Abstract;
using TurboAzApp.Repository.Konkret;

internal class SearchMenu
{
    private readonly TurboDbContext _context;

    public SearchMenu(TurboDbContext context)
    {
        _context = context;
    }
    public void DetailedSearch()
    {
        var city = new CityRepositroy(_context);
        var brand = new BrandRepositroy(_context);
        var car = new CarRepositroy(_context);

        bool exit = false;
        while (!exit)
        {
            ConsoleHelper.ClearAndPause();
            Console.WriteLine(@"
1 -> Seher uzre axtaris
2 -> Marka uzre axtaris
3 -> Rengine gore axtaris

0 -> Esas Menyuya qayit
");

            Console.Write("Secim edin: ");
            string? ch = Console.ReadLine();
            switch (ch)
            {
                case "1":
                    ConsoleHelper.ClearAndPause();
                    city.GetByCity();
                    ConsoleHelper.BackMenu();
                    break;

                case "2":
                    ConsoleHelper.ClearAndPause();
                    brand.GetByBrand();
                    ConsoleHelper.BackMenu();
                    break;
                case "3":
                    ConsoleHelper.ClearAndPause();
                    car.GetByCar();
                    ConsoleHelper.BackMenu();
                    break;
                case "0":
                    exit = true;
                    ConsoleHelper.ClearAndPause();
                    ConsoleHelper.WriteSuccess("Esas menyuya qaydilir...");
                    break;

                default:
                    ConsoleHelper.ClearAndPause();
                    ConsoleHelper.WriteError("Secim duzgun deyil");
                    break;
            }
        }
    }
}