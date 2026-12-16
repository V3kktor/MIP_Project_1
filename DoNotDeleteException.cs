namespace DoNotDelete{
public class DoNotDeleteException : Exception
{
    public DoNotDeleteException(string message):base(message){}
}
}