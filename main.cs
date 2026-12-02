using System;
using ProjectKeywords;
using ProjectModerator;
class Program
{
    static void PrintKeywordMenu()
    {
        Console.Clear();
            Console.WriteLine("-----Meniu-----");
            Console.WriteLine("1: Afiseaza Cuvintele Cheie;");
            Console.WriteLine("2: Adauga un cuvant cheie;");
            Console.WriteLine("3: Sterge un cuvant;");
            Console.WriteLine("0: EXIT.");
    }
    static void KeywordMenu()
    {
        string? temp;
        bool EXIT=false;
        while(!EXIT){
        PrintKeywordMenu();
        string? input=Console.ReadLine();
        switch (input)
        {
            case "0":
                EXIT=true;
            break;

            case "1":
                KeywordHandler kh= KeywordHandler.Instance;
                kh.Afisare();
                Console.WriteLine("Press any key to continue...");
                temp= Console.ReadLine();
            break;

            case "2":
                KeywordHandler khAdd=KeywordHandler.Instance;
                bool kwOK=false;
                while(!kwOK){
                    try{
                        Console.WriteLine("Dati cuvantul cheie pe care doriti sa il adaugati: ");

                        string? keyword=Console.ReadLine();
                            khAdd.AddKeyword(keyword);
                            kwOK=true;
                }catch(InvalidDataException e)
                        {
                            Console.WriteLine(e.Message);
                        }
                
                }
            break;
                    
            case "3":
                
                Console.WriteLine("Press any key to continue...");
                temp= Console.ReadLine();
            break;

            default:
                Console.WriteLine("Input invalid!");
                break;
        }
        
        
        }
    }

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
        
        while (!exit)
        {
            PrintMenu();

            string? input = Console.ReadLine();
            string? temp=null;
            switch (input)
            {
                case "1":
                    KeywordHandler kwdh=KeywordHandler.Instance;
                    Moderator mod= new Moderator(kwdh.GetKeywords());
                    string input_text = Console.ReadLine() ?? string.Empty;
                    ModerationResult rezultat = mod.Moderate(input_text);
                    Console.WriteLine("Verdict :" + rezultat.Verdict);
                    Console.WriteLine("Cuvinte gasite :" + string.Join(", ", rezultat.Found));
                    Console.WriteLine("Text dupa moderare :"+ rezultat.CensoredText);
                    Console.WriteLine("Press any key to continue...");
                    temp= Console.ReadLine();
                    
                    break;

                case "2":
                    KeywordMenu();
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