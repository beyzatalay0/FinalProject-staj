namespace Microsoft.EntityFrameworkCore.Query.Internal;

public class FileLogger : ILogger
{
    public void Log()
    {
        Console.WriteLine("VERİTABANINA LOGLANDI");
    }
}