namespace hw2.Prikol;

using System;

public static class Config
{
    public static string ConnectionString { get; } =
        "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class DatabaseService
{
    public void Connect()
    {
        string connectionString = Config.ConnectionString;
        // Логика 
        Console.WriteLine("Соединение с БД установлено.");
    }
}

public class LoggingService
{
    public void Log(string message)
    {
        string connectionString = Config.ConnectionString;

        Console.WriteLine($"Лог сохранён: {message}");
    }
}
