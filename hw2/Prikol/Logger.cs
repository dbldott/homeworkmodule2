namespace hw2.Prikol;

public class Logger
{
    private void Log(string level, string message)
    {
        Console.WriteLine($"{level}: {message}");
    }

    public void LogError(string message)
    {
        Log("ERROR", message);
    }

    public void LogWarning(string message)
    {
        Log("WARNING", message);
    }

    public void LogInfo(string message)
    {
        Log("INFO", message);
    }
}
