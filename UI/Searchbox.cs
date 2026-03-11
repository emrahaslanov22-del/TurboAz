using TurboAzApp.Helpers;
using TurboAzApp.Repository.Abstract;

internal class Searchbox
{

    public void DetailedSearch()
    {
        bool exit = false;
        while (!exit)
        {
            ConsoleHelper.ClearAndPause();
            Console.WriteLine(@"
1 -> Seher uzre axtaris
2 -> Marka/Model uzre axtaris
3 -> Rengine gore axtaris
4 -> Buraxlis iline gore axtaris
5 -> Qiymete gore axtaris
6 -> Yanacaq novune gore axtaris
7 -> Oturuculer qutusuna gore axtaris
0 -> Esas Menyuya qayit
");

            Console.Write("Secim edin: ");
            string? ch = Console.ReadLine();
            switch (ch)
            {
                case "1":
                    break;

                case "0":
                    exit = true;
                    ConsoleHelper.WriteSuccess("Esas menyuya qaydilir...");
                    break;

                default:
                    ConsoleHelper.WriteError("Secim duzgun deyil");
                    break;
            }
        }
    }
}