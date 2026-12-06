using System.Runtime.CompilerServices;
using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

public sealed class JsonOrderStreamImporter : IOrderStreamImporter
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public async IAsyncEnumerable<Order> StreamAsync(string path,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
            FileShare.Read, 4096, useAsync: true);

        int i = 0;
        IAsyncEnumerable<OrderDto?> dtos = JsonSerializer.DeserializeAsyncEnumerable<OrderDto?>(
            stream, Options, ct);

        await foreach (OrderDto? dto in dtos)
        {
            i++;
            if (dto is null)
                throw new DomainException($"Запис {i}: порожній запис.");

            Order order;
            try
            {
                order = Order.FromDto(dto);
            }
            catch (ArgumentException ex)
            {
                throw new DomainException($"Запис {i}: {ex.Message}", ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new DomainException($"Запис {i}: {ex.Message}", ex);
            }
            yield return order;
        }
    }
}
