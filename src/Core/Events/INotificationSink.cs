namespace Core.Events;

// Підписник, який передають сервісу через конструктор (ручна ін'єкція).
// Подія підписується динамічно (+=), а sink задається один раз при створенні сервісу.
public interface INotificationSink
{
    void Notify(OrderChangedEventArgs e);
}
