using Core.Domain;

namespace Core.Abstractions;

// Контракт сховища замовлень. Сервіс знає лише про цей інтерфейс.
public interface IOrderStore
{
    IReadOnlyList<Order> List();
    Order? GetById(string id);
    IReadOnlyList<Order> Find(Func<Order, bool> predicate);
    void Add(Order order);
    void Update(Order order);
}
