using System;
using ProjectModerator;
using Repository;
using DoNotDelete;

namespace KeywordMenuSpace
{
    public class KeywordMenu
    {
        private static void PrintKeywordMenu()
        {
            Console.Clear();
            Console.WriteLine("-----Meniu-----");
            Console.WriteLine("1: Afiseaza Cuvintele Cheie;");
            Console.WriteLine("2: Adauga un cuvant cheie;");
            Console.WriteLine("3: Sterge un cuvant;");
            Console.WriteLine("0: EXIT.");
        }

        public static async Task KwMenuAsync(Moderator moderator)
        {
            bool exit = false;
            while (!exit)
            {
                PrintKeywordMenu();
                string? input = Console.ReadLine();
                switch (input)
                {
                    case "0":
                        exit = true;
                        break;

                    case "1":
                        List<string> keywords = await KeywordRepository.Instance.GetAllAsync();
                        Console.WriteLine(keywords.Count == 0
                            ? "Nu exista cuvinte cheie."
                            : string.Join(", ", keywords));
                        WaitForContinue();
                        break;

                    case "2":
                        Console.WriteLine("Dati cuvantul cheie pe care doriti sa il adaugati:");
                        string? keywordToAdd = Console.ReadLine()?.Trim();
                        if (string.IsNullOrWhiteSpace(keywordToAdd))
                        {
                            Console.WriteLine("Cuvantul cheie nu poate fi gol.");
                        }
                        else if (await KeywordRepository.Instance.AddAsync(keywordToAdd))
                        {
                            moderator.AddKeyword(keywordToAdd);
                            Console.WriteLine("Cuvantul cheie a fost adaugat.");
                        }
                        else
                        {
                            Console.WriteLine("Cuvantul cheie exista deja.");
                        }
                        WaitForContinue();
                        break;

                    case "3":
                        Console.WriteLine("Ce cuvant doriti sa stergeti?");
                        string? keywordToDelete = Console.ReadLine()?.Trim();
                        try{if (string.IsNullOrWhiteSpace(keywordToDelete))
                        {
                            Console.WriteLine("Cuvantul cheie nu poate fi gol.");
                        }
                        else if (await KeywordRepository.Instance.DeleteAsync(keywordToDelete))
                        {
                            moderator.RemoveKeyword(keywordToDelete);
                            Console.WriteLine("Cuvantul cheie a fost sters.");
                        }
                        else
                        {
                            Console.WriteLine("Cuvantul nu exista.");
                        }
                        }catch(DoNotDeleteException e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        WaitForContinue();
                        break;

                    default:
                        Console.WriteLine("Input invalid!");
                        WaitForContinue();
                        break;
                }
            }
        }

        private static void WaitForContinue()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}