using System;
using ProjectKeywords;
using WrongInputE;
namespace KeywordMenuSpace
{
    
public class KeywordMenu{

static void PrintKeywordMenu()
    {
        Console.Clear();
            Console.WriteLine("-----Meniu-----");
            Console.WriteLine("1: Afiseaza Cuvintele Cheie;");
            Console.WriteLine("2: Adauga un cuvant cheie;");
            Console.WriteLine("3: Sterge un cuvant;");
            Console.WriteLine("0: EXIT.");
    }
public static void KwMenu()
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
            KeywordHandler khDEL= KeywordHandler.Instance;
                bool delOK=false;
                    while (!delOK)
                    {
                        Console.WriteLine("Ce cuvant doriti sa stergeti");
                        while (!delOK)
                        {
                            try
                            {
                                string? keywordToDelete= Console.ReadLine();
                                    if (khDEL.KwExists(keywordToDelete))
                                    {
                                        Console.WriteLine("Are you sure you want to delete this keyword?(Y/N)");
                                        bool doneConfirm=false;
                                        while(!doneConfirm){
                                        string? confirm=Console.ReadLine();
                                            if (confirm == null)
                                            {
                                                Console.WriteLine("Invalid input!");
                                            }
                                        else if(confirm.ToLower().Trim()== "y")
                                            {
                                                khDEL.DeleteKeyword(keywordToDelete);
                                                doneConfirm=true;
                                                delOK=true;
                                            }
                                        else if (confirm.ToLower().Trim() == "n")
                                            {
                                                Console.WriteLine("Keyword-ul nu a fost sters!");
                                                doneConfirm=true;
                                                delOK=true;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid input!");
                                            }
                                        }
                                    }else { Console.WriteLine("Cuvantul nu exista!");}
                            }
                            catch(WrongInputException e)
                            {
                                Console.WriteLine(e.Message);
                            }
                        }
                        
                    }
                Console.WriteLine("Press any key to continue...");
                temp= Console.ReadLine();
            break;

            default:
                Console.WriteLine("Input invalid!");
                break;
        }
        
        
        }
    }

}
}