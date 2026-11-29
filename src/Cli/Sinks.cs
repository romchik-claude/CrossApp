using Core.Events;

namespace Cli;

// Реалізація 1: виводить подію в консоль.
internal sealed class ConsoleSink : INotificationSink
{
    public void Notify(OrderChangedEventArgs e) =>
        Console.WriteLine($"[sink] {e.Kind} {e.OrderId} рядків={e.LinesCount} сума={e.Total:F2}");
}

// Реалізація 2: дописує подію у файл.
internal sealed class FileSink(string path) : INotificationSink
{
    private readonly string _path = path;

    public void Notify(OrderChangedEventArgs e)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.AppendAllText(_path, $"{e.At:HH:mm:ss} {e.Kind} {e.OrderId}{Environment.NewLine}");
    }
}

// Передає одну подію кільком підписникам підряд.
internal sealed class CompositeSink(params INotificationSink[] sinks) : INotificationSink
{
    private readonly INotificationSink[] _sinks = sinks;

    public void Notify(OrderChangedEventArgs e)
    {
        foreach (INotificationSink s in _sinks)
            s.Notify(e);
    }
}
