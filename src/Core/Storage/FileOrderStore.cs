using System.Text.Encodings.Web;
using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

public sealed class FileOrderStore(string path) : IOrderStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly Dictionary<string, Order> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _path = Path.GetFullPath(path);
    private bool _loaded;

    private void EnsureLoaded()
    {
        if (_loaded) return;
        if (File.Exists(_path))
        {
            List<OrderDto>? dtos;
            try
            {
                dtos = JsonSerializer.Deserialize<List<OrderDto>>(File.ReadAllText(_path), Options);
            }
            catch (JsonException ex)
            {
                throw new DomainException($"Файл даних пошкоджено ({_path}): {ex.Message}", ex);
            }

            foreach (OrderDto dto in dtos ?? [])
            {
                try
                {
                    Order order = Order.FromDto(dto); // ті самі перевірки, що й при створенні
                    _cache[order.Id] = order;
                }
                catch (ArgumentException ex)
                {
                    throw new DomainException($"Файл даних ({_path}): {ex.Message}", ex);
                }
                catch (InvalidOperationException ex)
                {
                    throw new DomainException($"Файл даних ({_path}): {ex.Message}", ex);
                }
            }
        }
        _loaded = true;
    }

    // Атомарний запис: спершу тимчасовий файл, потім переміщення з перезаписом.
    private void Flush()
    {
        string? dir = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        string tmp = _path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_cache.Values.Select(o => o.ToDto()).ToList(), Options));
        File.Move(tmp, _path, overwrite: true);
    }

    // Замінює весь вміст файлу колекцією. Використовує команда export.
    public void SaveAll(IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);
        _cache.Clear();
        foreach (Order order in orders)
            _cache[order.Id] = order;
        _loaded = true;
        Flush();
    }

    public IReadOnlyList<Order> List()
    {
        EnsureLoaded();
        return _cache.Values.ToList();
    }

    public Order? GetById(string id)
    {
        EnsureLoaded();
        return _cache.GetValueOrDefault(id);
    }

    public IReadOnlyList<Order> Find(Func<Order, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        EnsureLoaded();
        return _cache.Values.Where(predicate).ToList();
    }

    public void Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        EnsureLoaded();
        if (_cache.ContainsKey(order.Id))
            throw new InvalidOperationException($"Замовлення з id={order.Id} уже існує.");
        _cache.Add(order.Id, order);
        Flush();
    }

    public bool Remove(string id)
    {
        EnsureLoaded();
        if (!_cache.Remove(id))
            return false;
        Flush();
        return true;
    }

    public void Update(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        EnsureLoaded();
        if (!_cache.ContainsKey(order.Id))
            throw new InvalidOperationException($"Немає замовлення з id={order.Id} для оновлення.");
        _cache[order.Id] = order;
        Flush();
    }
}

