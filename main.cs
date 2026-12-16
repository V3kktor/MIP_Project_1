using System.Diagnostics;
using ProjectModerator;
using KeywordMenuSpace;
using UserInterfaces;
using StatsHandler;
using WrongInputE;
using Repository;

internal static class Program
{
    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("-----Meniu-----");
        Console.WriteLine("1: Moderaza un mesaj;");
        Console.WriteLine("2: Cuvinte-cheie;");
        Console.WriteLine("3: Moderare in lot;");
        Console.WriteLine("4: Statistici;");
        Console.WriteLine("0: EXIT.");
    }

    private static string ReadMessage()
    {
        string? message = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new WrongInputException("Mesajul nu poate fi gol!");
        }

        if (message.Trim().Length > 500)
        {
            throw new WrongInputException("Mesajul este prea lung! (max 500 caractere!)");
        }

        return message;
    }

    private static async Task<int> Main(string[] args)
    {
        if (args.Length > 0)
        {
            return await RunScanCommandAsync(args);
        }

        await KeywordRepository.Instance.InitializeAsync();
        await ModerationLogRepository.Instance.InitializeAsync();

        var moderator = new Moderator(await KeywordRepository.Instance.GetAllAsync());
        UserInterface ui = UserInterface.Instance;
        moderator.MessageModerated += ui.PrintModResult;

        ModerationStats stats = ModerationStats.Instance;
        moderator.MessageModerated += stats.RecordStats;

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                {
                    string message = string.Empty;
                    bool inputIsValid = false;
                    while (!inputIsValid)
                    {
                        Console.Clear();
                        Console.WriteLine("Dati mesajul de moderat:\n");
                        try
                        {
                            message = ReadMessage();
                            inputIsValid = true;
                        }
                        catch (WrongInputException exception)
                        {
                            Console.WriteLine(exception.Message);
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                        }
                    }

                    ModerationResult result = moderator.Moderate(message);
                    await ModerationLogRepository.Instance.LogAsync(result);
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
                }

                case "2":
                    await KeywordMenu.KwMenuAsync(moderator);
                    break;

                case "3":
                    await ProcessBatchAsync(moderator, ui);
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
                    Console.ReadKey();
                    break;
            }
        }

        return 0;
    }

    private static async Task<int> RunScanCommandAsync(string[] args)
    {
        if (args.Length != 2 || !string.Equals(args[0], "scan", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Utilizare: dotnet run -- scan <fisier.txt>");
            return 1;
        }

        string path = args[1];
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            Console.Error.WriteLine($"Fisierul nu exista sau calea este invalida: {path}");
            return 1;
        }

        await KeywordRepository.Instance.InitializeAsync();
        await ModerationLogRepository.Instance.InitializeAsync();
        var moderator = new Moderator(await KeywordRepository.Instance.GetAllAsync());

        int processed = 0;
        int permitted = 0;
        int censored = 0;
        int blocked = 0;
        Stopwatch stopwatch = Stopwatch.StartNew();

        await foreach (string line in File.ReadLinesAsync(path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            ModerationResult result = moderator.Moderate(line);
            await ModerationLogRepository.Instance.LogAsync(result);
            processed++;

            switch (result.Verdict)
            {
                case Verdict.Permis:
                    permitted++;
                    break;
                case Verdict.Cenzurat:
                    censored++;
                    break;
                case Verdict.Blocat:
                    blocked++;
                    break;
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Mesaje procesate: {processed}");
        Console.WriteLine($"Permis: {permitted}");
        Console.WriteLine($"Cenzurat: {censored}");
        Console.WriteLine($"Blocat: {blocked}");
        Console.WriteLine($"Timp total: {stopwatch.ElapsedMilliseconds} ms");
        Console.ReadKey();
        return blocked == 0 ? 0 : 1;
    }

    private static async Task ProcessBatchAsync(Moderator moderator, UserInterface ui)
    {
        string path;
        while (true)
        {
            Console.WriteLine("Dati calea catre fisierul text:");
            string? inputPath = Console.ReadLine();
            if (inputPath is null)
            {
                Console.WriteLine("Calea catre fisier nu a fost furnizata.");
                return;
            }

            path = inputPath.Trim();
            if (File.Exists(path))
            {
                break;
            }

            Console.WriteLine("Fisierul nu exista. Incercati din nou.");
        }

        int processed = 0;
        int permitted = 0;
        int censored = 0;
        int blocked = 0;
        Stopwatch stopwatch = Stopwatch.StartNew();
        moderator.MessageModerated -= ui.PrintModResult;

        try
        {
            await foreach (string line in File.ReadLinesAsync(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                ModerationResult result = moderator.Moderate(line);
                await ModerationLogRepository.Instance.LogAsync(result);
                processed++;

                switch (result.Verdict)
                {
                    case Verdict.Permis:
                        permitted++;
                        break;
                    case Verdict.Cenzurat:
                        censored++;
                        break;
                    case Verdict.Blocat:
                        blocked++;
                        break;
                }
            }
        }
        finally
        {
            stopwatch.Stop();
            moderator.MessageModerated += ui.PrintModResult;
        }

        Console.WriteLine($"Mesaje procesate: {processed}");
        Console.WriteLine($"Permis: {permitted}");
        Console.WriteLine($"Cenzurat: {censored}");
        Console.WriteLine($"Blocat: {blocked}");
        Console.WriteLine($"Timp total: {stopwatch.ElapsedMilliseconds} ms");
    }
}
