using hw2.Prikol;

class Program
{
    static void Main(string[] args)
    {
        // драй
        var logger = new Logger();
        logger.LogError("File not found");
        logger.LogWarning("Low disk space");
        logger.LogInfo("Operation completed succesfuly");

        // кисс
        DatabaseService dbService = new DatabaseService();
        dbService.Connect();

        LoggingService logService = new LoggingService();
        logService.Log("Подключение выполнено успешно.");

        var processor = new NumberProcessor();
        int[] numbers = { -3, 0, 5, 10, -7, 2 };

        Console.WriteLine("Положительные числа:");
        processor.ProcessNumbers(numbers);

        // ягни
        var processor2 = new SimpleProcessor();
        int[] numbers2 = { -1, 5, 0, 2, -7, 10 };

        Console.WriteLine("Положительные числа (отсортированные):");
        processor2.PrintPositiveNumbers(numbers2);

        Console.WriteLine("\nДеление:");
        Console.WriteLine($"10 / 2 = {processor2.Divide(10, 2)}");
        Console.WriteLine($"10 / 0 = {processor2.Divide(10, 0)}"); // вернёт 0

        // файлридер репортгенератор
        var user = new User("Nikolay", "test@example.com", "Some Street 123");
        Console.WriteLine($"\nПользователь: {user.Name}, Email: {user.Email}, Address: {user.Address}");

        var reader = new FileReader();
        string fileContent = reader.ReadFile("data.txt");
        Console.WriteLine($"Файл прочитан: {fileContent}");

        var reportGen = new ReportGenerator();
        reportGen.GenerateReport("Отчёт по пользователям: только что протестировано.");
    }
    //я не уверен что так надо но я убрал хтмл отчет эксель отчет типа по ягни вроде бы это пока не надо
}