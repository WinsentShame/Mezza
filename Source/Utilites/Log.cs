using System.Text;

namespace Mezza;

public enum LogLevel { Debug = 0, Info = 1, Warn = 2, Error = 3 }

public static class Log
{
    private static readonly object sync = new();
    private static StreamWriter? writer;
    private static readonly string filePath = Path.Combine(Path.GetTempPath(), "Mezza", "mezza.log");

    public static LogLevel MinLevel { get; set; } = LogLevel.Debug;

    public static void Debug(string m) => Write(LogLevel.Debug, m);
    public static void Info(string m) => Write(LogLevel.Info, m);
    public static void Warn(string m) => Write(LogLevel.Warn, m);
    public static void Error(string m) => Write(LogLevel.Error, m);
    public static void Error(string m, Exception ex) => Write(LogLevel.Error, m + ": " + ex);

    private static void Write(LogLevel level, string msg)
    {
        if (level < MinLevel) return;
        try
        {
            string line = $"{DateTime.Now:HH:mm:ss.fff} [{level}] [{Environment.CurrentManagedThreadId}] {msg}";
            lock (sync)
            {
                if (writer == null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                    writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite),
                        new UTF8Encoding(false))
                    { AutoFlush = true };
                    writer.WriteLine("==== Mezza log started " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====");
                }
                writer.WriteLine(line);
            }
        }
        catch { }
    }

    public static void Reset()
    {
        lock (sync)
        {
            try { writer?.Dispose(); } catch { }
            writer = null;
            try { if (File.Exists(filePath)) File.Delete(filePath); } catch { }
        }
    }
}
