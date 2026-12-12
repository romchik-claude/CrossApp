namespace Api.Contracts;

// Вхідний DTO з валідацією. Порушення повертаються як словник: поле -> повідомлення.
public sealed record SaveOrderRequest(string? Customer, List<OrderLineRequest>? Lines)
{
    public bool TryValidate(out Dictionary<string, string[]> errors)
    {
        var found = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Customer) || Customer.Length > 50)
            found[nameof(Customer)] = ["Ідентифікатор клієнта обов'язковий, до 50 символів."];

        if (Lines is null || Lines.Count == 0)
        {
            found[nameof(Lines)] = ["Замовлення має містити хоча б один рядок."];
        }
        else
        {
            for (int i = 0; i < Lines.Count; i++)
            {
                OrderLineRequest line = Lines[i];
                if (string.IsNullOrWhiteSpace(line.ProductId) || line.ProductId.Length > 20)
                    found[$"Lines[{i}].ProductId"] = ["Код товару обов'язковий, до 20 символів."];
                if (string.IsNullOrWhiteSpace(line.Name) || line.Name.Length > 200)
                    found[$"Lines[{i}].Name"] = ["Назва обов'язкова, до 200 символів."];
                if (line.Price <= 0)
                    found[$"Lines[{i}].Price"] = ["Ціна має бути більшою за нуль."];
                if (line.Quantity <= 0)
                    found[$"Lines[{i}].Quantity"] = ["Кількість має бути більшою за нуль."];
            }
        }

        errors = found;
        return found.Count == 0;
    }
}

public sealed record OrderLineRequest(string? ProductId, string? Name, decimal Price, int Quantity);
