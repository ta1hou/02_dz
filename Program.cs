//00
public enum LogLevel
{
    Error,
    Warning,
    Info
}

public class Config
{
    public static string ConnectionString { get; } =
        "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class Logger
{
    public void Log(string message, LogLevel level)
    {
        Console.WriteLine($"{level.ToString().ToUpper()}: {message}");
    }
}

public class DatabaseService
{
    public void Connect()
    {
        string connectionString = Config.ConnectionString;
        Console.WriteLine($"Подключение к базе данных: {connectionString}");
    }
}

public class LoggingService
{
    private readonly Logger _logger = new Logger();

    public void LogToDatabase(string message, LogLevel level)
    {
        string connectionString = Config.ConnectionString;
        Console.WriteLine($"Запись лога в базу данных ({connectionString})...");
        _logger.Log(message, level);
    }
}

//01
public class NumberProcessor
{

    public void ProcessNumbers(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            return;

        foreach (var number in numbers)
        {
            if (number > 0)
                Console.WriteLine(number);
        }
    }

    public void PrintPositiveNumbers(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            return;

        Array.Sort(numbers);

        foreach (var number in numbers)
        {
            if (number > 0)
                Console.WriteLine(number);
        }
    }

    public int Divide(int a, int b)
    {
        if (b == 0)
            return 0;

        return a / b;
    }
}

//02
public class User
{
    public string Name { get; set; }
}

public class FileReader
{
    public string ReadFile(string filePath)
    {
        return File.ReadAllText(filePath);
    }
}

public class ReportGenerator
{
    public void GeneratePdfReport()
    {
        Console.WriteLine("PDF отчет сгенерирован.");
    }
}


