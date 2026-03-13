using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;

namespace TurboAzApp.Helpers
{
    static internal class ConsoleHelper
    {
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

        public static void BackMenu()
        {
            ConsoleKey key = ConsoleKey.NoName;

            Console.WriteLine("\n0 -> Esas menyuya qayit");
            Console.Write("Secim edin: ");
            while (key != ConsoleKey.D0)
            {
                key = Console.ReadKey(true).Key;

                if (key != ConsoleKey.D0)
                {
                    ClearAndPause();
                    WriteError("0 duymesine basin");
                }
            }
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
                WriteError("Secim sefdir");
            }
        }

        public static string ReadEmail(string message)
        {
            while (true)
            {
                Console.WriteLine($"{message}");
                Console.Write("Daxil edin: ");
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input) && EmailAndPhone.IsValidEmail(input))
                    return input;

                WriteError("Email duzgun daxil edilmeyib");
                ClearAndPause();
            }
        }

        public static string ReadPhone(string message)
        {
            while (true)
            {
                Console.WriteLine($"{message}");
                Console.Write("Daxil edin: ");
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input) && EmailAndPhone.IsValidAzerbaijanPhone(input))
                    return input;

                WriteError("Nomre duzgun daxil edilmeyib numune:(0551110022)");
                ClearAndPause();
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
                Console.Write("daxil edin: ");
                string? input = Console.ReadLine();
                input = input?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    ClearAndPause();
                    WriteError("Bu sahe bos qalmamalidir");
                    continue;
                }

                if (!input.All(c => char.IsLetter(c)))
                {
                    ClearAndPause();
                    WriteError("Bu saheye reqem daxil edilmemelidir");
                    continue;
                }
                return input;
            }
        }

        public static string ReadStringNumber(string mes)
        {
            while (true)
            {
                Console.WriteLine($"{mes}");
                Console.Write("daxil edin: ");
                string? input = Console.ReadLine();
                input = input?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    ClearAndPause();
                    WriteError("Bu sahe bos qalmamalidir");
                    continue;
                }

                if (!input.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)))
                {
                    ClearAndPause();
                    WriteError("Bu saheye reqem ve herifler daxil edilmelidir");
                    continue;
                }
                return input;
            }
        }
    }
}
