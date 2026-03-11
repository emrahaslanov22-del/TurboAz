using Microsoft.EntityFrameworkCore;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Abstract;
using TurboAzApp.Repository.Konkret;
using TurboAzApp.Repository.Misc;
using TurboAzApp.UI;

namespace TurboAzApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new TurboDbContext();

            ConsoleHelper.Seed(context);

            var admin = context.Users.First(u => u.Username == "Admin");

            var repos = new RepositoryManager(context);

            var carRepo = new CarRepositroy(
                context,
                admin,
                repos.BrandRepo,
                repos.ModelRepo,
                repos.CityRepo,
                repos.BanTypeRepo,
                repos.FuelRepo,
                repos.TransRepo
            );

            var menu = new Menu(carRepo);
            menu.AppStarter();
        }
    }
}