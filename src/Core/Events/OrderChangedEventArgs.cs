namespace Core.Events;

// Дані події: що змінилось і який стан замовлення після зміни.
public sealed class OrderChangedEventArgs(
    string orderId, OrderChangeKind kind, int linesCount, decimal total) : EventArgs
{
    public string OrderId { get; } = orderId;
    public OrderChangeKind Kind { get; } = kind;
    public int LinesCount { get; } = linesCount;   // скільки рядків стало після зміни
    public decimal Total { get; } = total;         // яка сума стала після зміни
    public DateTimeOffset At { get; } = DateTimeOffset.Now;
}
