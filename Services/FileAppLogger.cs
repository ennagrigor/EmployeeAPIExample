public class FileAppLogger : IAppLogger
{
    private static readonly object _lock = new();
    private readonly string _path;

    public FileAppLogger()
    {
        var dir = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "app.log");
    }

    public void Log(string message)
    {
        lock (_lock)
        {
            File.AppendAllText(_path, $"{DateTime.UtcNow:O} {message}{Environment.NewLine}");
        }
    }
}
