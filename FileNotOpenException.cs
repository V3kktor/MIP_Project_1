namespace FileException{
public class FileNotOpenException : Exception
{
    public FileNotOpenException(string? message) : base(message)
    {
        
    }
}
}