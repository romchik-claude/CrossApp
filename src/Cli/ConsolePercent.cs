namespace Cli;

// Підписник прогресу: малює відсоток в одному рядку консолі.
internal sealed class ConsolePercent : IProgress<int>
{
    public void Report(int value)
    {
        Console.Write($"\rІмпорт: {value,3}%");
        if (value >= 100)
            Console.WriteLine();
    }
}
