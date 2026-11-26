using System;
using ProjectModerator;
class Program
{
    static void PrintMenu()
    {
        Console.Clear();
            Console.WriteLine("-----Meniu-----");
            Console.WriteLine("1: Moderaza un mesaj;");
            Console.WriteLine("2: Cuvinte-cheie;");
            Console.WriteLine("3: Moderare in lot;");
            Console.WriteLine("4: Statistici;");
            Console.WriteLine("0: EXIT.");
    }
    static void Main()
    {
        bool exit = false;
        List<string> tempKeywords=new List<string>() {"prost","kys","fuck","stupid","spam"};
        while (!exit)
        {
            PrintMenu();

            string? input = Console.ReadLine();
            string? temp=null;
            switch (input)
            {
                case "1":
                    Moderator mod= new Moderator(tempKeywords);
                    string input_text = Console.ReadLine() ?? string.Empty;
                    ModerationResult rezultat = mod.Moderate(input_text);
                    Console.WriteLine("Verdict :" + rezultat.Verdict);
                    Console.WriteLine("Cuvinte gasite :" + string.Join(", ", rezultat.Found));
                    Console.WriteLine("Text dupa moderare :"+ rezultat.CensoredText);
                    Console.WriteLine("Press any key to continue...");
                    temp= Console.ReadLine();
                    break;

                case "2":
                    Console.WriteLine("Not implemented yet!");
                    Console.WriteLine("Press any key to continue...");
                    temp= Console.ReadLine();
                    break;

                case "3":
                    Console.WriteLine("Not implemented yet!");
                    Console.WriteLine("Press any key to continue...");
                    temp= Console.ReadLine();
                    break;

                case "4":
                    Console.WriteLine("Not implemented yet!");
                    Console.WriteLine("Press any key to continue...");
                    temp= Console.ReadLine();
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid Input!");
                    Console.WriteLine("Press any key to continue...");
                    temp= Console.ReadLine();
                    break;
            }
        }
    }
}