using System;
using ProjectKeywords;
using ProjectModerator;
using KeywordMenuSpace;
using UserInterfaces;
using StatsHandler;
using WrongInputE;


string ReadMessage()
{
    string? to_return;
    to_return=Console.ReadLine();
    if(to_return==null)
    {
        throw new WrongInputException("Mesaj inexistent!");
    }else if(to_return.IsWhiteSpace())
    {
        throw new WrongInputException("Mesajul nu poate fi gol!");

    }else if(to_return.Trim().Length>500)
    {
        throw new WrongInputException("Mesajul este prea lung! (max 500 caractere!)");
    }
    return to_return;
}

void PrintMenu()
{
    Console.Clear();
    Console.WriteLine("-----Meniu-----");
    Console.WriteLine("1: Moderaza un mesaj;");
    Console.WriteLine("2: Cuvinte-cheie;");
    Console.WriteLine("3: Moderare in lot;");
    Console.WriteLine("4: Statistici;");
    Console.WriteLine("0: EXIT.");
}

bool exit = false;
KeywordHandler kwdh = KeywordHandler.Instance;
Moderator mod = new Moderator(kwdh.GetKeywords());
UserInterface UI = UserInterface.Instance;
mod.MessageModerated += UI.PrintModResult;
ModerationStats stats = ModerationStats.Instance;
mod.MessageModerated += stats.RecordStats;
while (!exit)
{
    PrintMenu();

    string? input = Console.ReadLine();
    string? temp = null;
    switch (input)
    {
        case "1":
            string input_text ="";
            bool inputOK=false;
            while (!inputOK)
            {
                Console.Clear();
                Console.WriteLine("Dati mesajul de moderat: \n");
                try{
                    input_text=ReadMessage();
                    inputOK=true;
                }
                catch (WrongInputException e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
                
            }
            
            ModerationResult rezultat = mod.Moderate(input_text);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

            break;

        case "2":
            KeywordMenu.KwMenu();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;

        case "3":
            Console.WriteLine("Not implemented yet!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;

        case "4":
        Console.Clear();
            Console.WriteLine("Statisticile moderatorului:\n");
            Console.WriteLine(stats);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;

        case "0":
            exit = true;
            break;

        default:
            Console.WriteLine("Invalid Input!");
            Console.WriteLine("Press any key to continue...");
            temp = Console.ReadLine();
            break;
    }
}
