namespace Core.Reports;

public static class ReportExtensions
{
    // Топ-N: основний ключ за спаданням, другий ключ для однакових значень.
    public static IReadOnlyList<T> TopBy<T>(this IEnumerable<T> source, Func<T, decimal> key,
        Func<T, string> tieBreaker, int n) =>
        source.OrderByDescending(key).ThenBy(tieBreaker, StringComparer.Ordinal).Take(n).ToList();
}
