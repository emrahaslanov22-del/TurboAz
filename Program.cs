using Microsoft.EntityFrameworkCore;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Abstract;
using TurboAzApp.Repository.Konkret;
using TurboAzApp.UI;

namespace TurboAzApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new TurboDbContext();

            var TurboAz = new Menu(context);
            TurboAz.AppStarter();

        }
    }
}