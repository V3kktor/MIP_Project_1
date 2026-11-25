using System;


class Program
{
    
    static void Main()
    {
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("-----Meniu-----");
            Console.WriteLine("0: EXIT.");

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.WriteLine("Hello, World!");
                    Console.WriteLine("Press any key to continue...");
                    string? temp= Console.ReadLine();
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid Input");
                    break;
            }
        }
    }
}