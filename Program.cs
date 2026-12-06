using System.Text;

public record LogRecord(string Level, string Text);

public interface ILogHandler
{
    void Handle(LogRecord record);
}

public class ConsoleHandler : ILogHandler
{
    public void Handle(LogRecord record)
    {
        Console.WriteLine($"[{record.Level}] {record.Text}");
    }
}

public class FileHandler : ILogHandler
{
    private readonly string _filename;
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

    public FileHandler(string filename)
    {
        _filename = filename ?? throw new ArgumentNullException(nameof(filename));
    }

    public void Handle(LogRecord record)
    {
        File.AppendAllText(_filename, $"[{record.Level}] {record.Text}\n", Utf8NoBom);
    }
}

public class Logger : IEnumerable<LogRecord>
{
    public static readonly string[] Levels = { "INFO", "WARN", "ERROR" };

    private readonly LinkedList<LogRecord> _buffer = new();
    private readonly int _maxRecords;
    private readonly List<ILogHandler> _handlers;

    public Logger(int maxRecords = 5, IEnumerable<ILogHandler>? handlers = null)
    {
        if (maxRecords <= 0)
            throw new ArgumentException("maxRecords должно быть положительным целым числом");
        _maxRecords = maxRecords;
        _handlers = handlers?.ToList() ?? new List<ILogHandler>();
    }

    private static void ValidateLevel(string level)
    {
        if (level != "INFO" && level != "WARN" && level != "ERROR")
            throw new ArgumentException($"Неизвестный уровень: {level}");
    }

    public LogRecord Log(string level, string text)
    {
        ValidateLevel(level);                 
        var record = new LogRecord(level, text);

        _buffer.AddLast(record);              
        while (_buffer.Count > _maxRecords)  
            _buffer.RemoveFirst();

        foreach (var h in _handlers) h.Handle(record);
        return record;
    }

    public LogRecord LogInfo(string text)  => Log("INFO",  text);
    public LogRecord LogWarn(string text)  => Log("WARN",  text);
    public LogRecord LogError(string text) => Log("ERROR", text);

    public List<LogRecord> GetByLevel(string level)
    {
        ValidateLevel(level);
        return _buffer.Where(r => r.Level == level).ToList();
    }

    public Dictionary<string, int> GetStatistics()
    {
        var counter = new Dictionary<string, int>();
        foreach (var lvl in Levels) counter[lvl] = 0;
        foreach (var r in _buffer) counter[r.Level]++;
        return counter;
    }

    public Dictionary<string, List<LogRecord>> GroupByLevel()
    {
        var grouped = new Dictionary<string, List<LogRecord>>();
        foreach (var lvl in Levels) grouped[lvl] = new List<LogRecord>();
        foreach (var r in _buffer) grouped[r.Level].Add(r);
        return grouped;
    }

    public void Clear() => _buffer.Clear();

    public int Count => _buffer.Count;

    public LogRecord this[int index]
    {
        get
        {
            if (index < 0) index += _buffer.Count;
            if (index < 0 || index >= _buffer.Count)
                throw new IndexOutOfRangeException($"Индекс {index} за пределами буфера (size={_buffer.Count})");
            return _buffer.ElementAt(index);
        }
    }

    public IEnumerator<LogRecord> GetEnumerator() => _buffer.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

// ===== Тесты =====
class Program
{
    static void Main()
    {
        const string filePath = "log.txt";
        if (File.Exists(filePath)) File.Delete(filePath);

        var logger = new Logger(
            maxRecords: 3,
            handlers: new ILogHandler[] { new ConsoleHandler(), new FileHandler(filePath) });

        Console.WriteLine("=== Добавление сообщений ===");
        logger.LogInfo("Старт");
        logger.LogWarn("Мало памяти");
        logger.LogError("Нет соединения");
        logger.LogInfo("Повторный запуск");

        Console.WriteLine($"\nlen(logger) = {logger.Count}");

        Console.WriteLine("\n=== Статистика (Counter) ===");
        foreach (var kv in logger.GetStatistics())
            Console.WriteLine($"  {kv.Key}: {kv.Value}");

        Console.WriteLine("\n=== Группировка (defaultdict) ===");
        foreach (var kv in logger.GroupByLevel())
            Console.WriteLine($"  {kv.Key}: [{string.Join(", ", kv.Value.Select(r => r.Text))}]");

        Console.WriteLine("\n=== Фильтрация INFO ===");
        foreach (var r in logger.GetByLevel("INFO"))
            Console.WriteLine($"  [{r.Level}] {r.Text}");

        Console.WriteLine("\n=== Индексация ===");
        Console.WriteLine($"  logger[0]  = {logger[0].Text}");
        Console.WriteLine($"  logger[-1] = {logger[-1].Text}");
        try { Console.WriteLine(logger[99]); }
        catch (IndexOutOfRangeException e) { Console.WriteLine($"  IndexError: {e.Message}"); }

        Console.WriteLine("\n=== Перебор через foreach ===");
        foreach (var r in logger)
            Console.WriteLine($"  [{r.Level}] {r.Text}");

        Console.WriteLine("\n=== Два независимых журнала ===");
        var logger2 = new Logger(2);
        logger2.LogInfo("Второй журнал — A");
        logger2.LogInfo("Второй журнал — B");
        Console.WriteLine($"  logger1.Count = {logger.Count}, logger2.Count = {logger2.Count}");

        Console.WriteLine("\n=== Неизвестный уровень ===");
        try { logger.Log("DEBUG", "test"); }
        catch (ArgumentException e) { Console.WriteLine($"  log(): {e.Message}"); }
        try { logger.GetByLevel("DEBUG"); }
        catch (ArgumentException e) { Console.WriteLine($"  get_by_level(): {e.Message}"); }

        Console.WriteLine("\n=== clear() ===");
        logger.Clear();
        Console.WriteLine($"  len = {logger.Count}, " +
                          $"sum(stats) = {logger.GetStatistics().Values.Sum()}, " +
                          $"group INFO = {logger.GroupByLevel()["INFO"].Count}");

        Console.WriteLine("\n=== Содержимое log.txt ===");
        Console.WriteLine(File.ReadAllText(filePath));
    }
}