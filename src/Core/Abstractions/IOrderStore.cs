using Core.Domain;

namespace Core.Abstractions;

// Контракт сховища замовлень. Remove потрібен для видалення чернеток.
public interface IOrderStore
{
    IReadOnlyList<Order> List();
    Order? GetById(string id);
    IReadOnlyList<Order> Find(Func<Order, bool> predicate);
    void Add(Order order);
    void Update(Order order);
    bool Remove(string id);
}
