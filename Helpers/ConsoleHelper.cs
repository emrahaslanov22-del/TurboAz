using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Helpers
{
    static internal class ConsoleHelper
    {
        public static void Seed(TurboDbContext context)
        {

            if (!context.BanTypes.Any())
            {
                context.BanTypes.AddRange
                    (
                    new BanType { Id = Guid.NewGuid(), Name = "Sedan" },
                    new BanType { Id = Guid.NewGuid(), Name = "SUV" },
                    new BanType { Id = Guid.NewGuid(), Name = "Hatchback" }
                    );
                context.SaveChanges();
            }
            if (!context.Brands.Any())
            {
                context.Brands.AddRange(
                    new Brand { Id = Guid.NewGuid(), Name = "BMW", CountryOfIssue = "Germany" },
                    new Brand { Id = Guid.NewGuid(), Name = "Toyota", CountryOfIssue = "Japan" },
                    new Brand { Id = Guid.NewGuid(), Name = "Mercedes", CountryOfIssue = "Germany" },
                    new Brand { Id = Guid.NewGuid(), Name = "BYD", CountryOfIssue = "China" },
                    new Brand { Id = Guid.NewGuid(), Name = "Cadillac", CountryOfIssue = "USA" },
                    new Brand { Id = Guid.NewGuid(), Name = "Togg", CountryOfIssue = "Turkey" }
                );
                context.SaveChanges();
            }

            if (!context.Models.Any())
            {

                var brands = context.Brands.ToDictionary(b => b.Name, b => b.Id);

                context.Models.AddRange(
                    new Model { Id = Guid.NewGuid(), Name = "F10", BrandId = brands["BMW"] },
                    new Model { Id = Guid.NewGuid(), Name = "X5", BrandId = brands["BMW"] },

                    new Model { Id = Guid.NewGuid(), Name = "Corolla", BrandId = brands["Toyota"] },
                    new Model { Id = Guid.NewGuid(), Name = "RAV4", BrandId = brands["Toyota"] },

                    new Model { Id = Guid.NewGuid(), Name = "C180", BrandId = brands["Mercedes"] },
                    new Model { Id = Guid.NewGuid(), Name = "E200", BrandId = brands["Mercedes"] },

                    new Model { Id = Guid.NewGuid(), Name = "Tang", BrandId = brands["BYD"] },
                    new Model { Id = Guid.NewGuid(), Name = "Han", BrandId = brands["BYD"] },

                    new Model { Id = Guid.NewGuid(), Name = "CT5", BrandId = brands["Cadillac"] },
                    new Model { Id = Guid.NewGuid(), Name = "Escalade", BrandId = brands["Cadillac"] },

                    new Model { Id = Guid.NewGuid(), Name = "T10", BrandId = brands["Togg"] },
                    new Model { Id = Guid.NewGuid(), Name = "T20", BrandId = brands["Togg"] }
                );

                context.SaveChanges();
            }

            if (!context.Cities.Any())
            {
                context.Cities.AddRange
                    (
                    new City { Id = Guid.NewGuid(), Name = "Baku" },
                    new City { Id = Guid.NewGuid(), Name = "Agdam" },
                    new City { Id = Guid.NewGuid(), Name = "Ganja" }
                    );
                context.SaveChanges();
            }


            if (!context.FuelTypes.Any())
            {
                context.FuelTypes.AddRange(
                    new FuelType { Id = Guid.NewGuid(), Name = "Petrol" },
                    new FuelType { Id = Guid.NewGuid(), Name = "Diesel" },
                    new FuelType { Id = Guid.NewGuid(), Name = "Electiric" },
                    new FuelType { Id = Guid.NewGuid(), Name = "PHEV" }
                );
                context.SaveChanges();
            }


            if (!context.Transmissions.Any())
            {
                context.Transmissions.AddRange(
                    new Transmission { Id = Guid.NewGuid(), Name = "Manual" },
                    new Transmission { Id = Guid.NewGuid(), Name = "Automatic" }
                );
                context.SaveChanges();
            }

        }
        public static void WriteSuccess(string message)
        {

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void ClearAndPause(int ms = 1000)
        {
            Thread.Sleep(ms);
            Console.Clear();
        }

        public static int ReadNumber(string mes)
        {
            int value;
            while (true)
            {
                Console.WriteLine($"{mes}");
                Console.Write("Secim edin: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out value))
                    return value;
                WriteError("Reqem daxil edin");
            }
        }
        public static int ReadNumberInRange(int min, int max)
        {
            int value;
            while (true)
            {
                Console.WriteLine($"{min} {max}");
                Console.Write("Secim edin: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out value) && value >= min && value <= max)
                    return value;
                WriteError($"Secim sefdir");
            }
        }
        public static decimal ReadDecimal(string mes)
        {
            decimal value;
            while (true)
            {
                Console.WriteLine($"{mes}");
                Console.Write("Secim edin: ");
                string? input = Console.ReadLine();
                if (decimal.TryParse(input, out value))
                    return value;
                WriteError("Qiymet duzgun daxil edilmeyib, reqem daxil edin");
            }
        }

        public static double ReadDouble(string mes)
        {
            double value;
            while (true)
            {
                Console.WriteLine($"{mes}");
                Console.Write("Secim edin: ");
                string? input = Console.ReadLine();
                if (double.TryParse(input, out value))
                    return value;
                WriteError("Mator gucu duzgun daxil edilmeyib");
            }
        }

        public static string ReadString(string mes)
        {
            while (true)
            {
                Console.WriteLine($"{mes}");
                Console.Write("Secim edin: ");
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                WriteError("Tab bosluqundan istfade etmeyin");
            }
        }

        public static T SelectFromList<T>(List<T> list, Func<T, string> selector, string message)
        {
            Console.WriteLine(message);

            int index = 1;
            foreach (var item in list)
            {
                Console.WriteLine($"{index} -> {selector(item)}");
                index++;
            }

            int choice = ReadNumberInRange(1, list.Count);
            return list[choice - 1];
        }
    }
}
