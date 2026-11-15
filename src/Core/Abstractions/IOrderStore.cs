using Core.Domain;

namespace Core.Abstractions;

// Контракт сховища замовлень. Сервіс знає лише про цей інтерфейс.
public interface IOrderStore
{
    IReadOnlyList<Order> List();
    Order? GetById(string id);
    void Add(Order order);
    void Update(Order order);
}
