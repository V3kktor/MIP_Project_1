using ProjectModerator;
using System;
namespace UserInterfaces{
public sealed class UserInterface
{
    private static UserInterface? _instance;
    public static UserInterface Instance
    {   get{
            if(_instance==null)
            {
                _instance=new UserInterface();
            }
            return _instance;
    }
    }
    protected void PrintAll(ModerationResult rezultat){

                Console.WriteLine("Verdict :" + rezultat.Verdict);
                    Console.WriteLine("Cuvinte gasite :" + string.Join(", ", rezultat.Found));
                    Console.WriteLine("Text dupa moderare :"+ rezultat.CensoredText);
        

    }
    public UserInterface(){}
    public void PrintModResult(ModerationResult result)
    {
        switch(result.Verdict.ToString()){

        case "Permis":
                Console.ForegroundColor=ConsoleColor.Green;
                PrintAll(result);
                Console.ResetColor();
        break;

        case "Cenzurat":
                Console.ForegroundColor=ConsoleColor.Yellow;
                PrintAll(result);
                Console.ResetColor();
        break;

        case "Blocat":
                Console.ForegroundColor=ConsoleColor.Red;
                PrintAll(result);
                Console.ResetColor();
        break;
        default:
        break;

    }
    
    }

}}