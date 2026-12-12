using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

// Декоратор: той самий контракт, інша поведінка (кеш читань за id і списку).
public sealed class CachingOrderStore(IOrderStore inner) : IOrderStore
{
    private readonly IOrderStore _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    private readonly Dictionary<string, Order?> _byId = new(StringComparer.OrdinalIgnoreCase);
    private IReadOnlyList<Order>? _all;

    // Скільки запитів пішло у внутрішнє сховище (для демонстрації кешу).
    public int InnerCalls { get; private set; }

    public IReadOnlyList<Order> List()
    {
        if (_all is null)
        {
            InnerCalls++;
            _all = _inner.List();
        }
        return _all;
    }

    public Order? GetById(string id)
    {
        if (!_byId.TryGetValue(id, out Order? cached))
        {
            InnerCalls++;
            cached = _inner.GetById(id);
            _byId[id] = cached;
        }
        return cached;
    }

    // Пошук за умовою не кешуємо: предикат може відрізнятися від виклику до виклику.
    public IReadOnlyList<Order> Find(Func<Order, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        InnerCalls++;
        return _inner.Find(predicate);
    }

    public bool Remove(string id)
    {
        bool removed = _inner.Remove(id);
        Invalidate();
        return removed;
    }

    public void Add(Order order)
    {
        _inner.Add(order);
        Invalidate();
    }

    public void Update(Order order)
    {
        _inner.Update(order);
        Invalidate();
    }

    // Будь-яка зміна скидає кеш читань, інакше GetById і List повернуть старі дані.
    private void Invalidate()
    {
        _all = null;
        _byId.Clear();
    }
}

