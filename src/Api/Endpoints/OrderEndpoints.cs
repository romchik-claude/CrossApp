using Api.Contracts;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration;

namespace Api.Endpoints;

public static class OrderEndpoints
{
    private const string ConflictTitle = "Конфлікт стану";
    private const string ConfirmedDetail = "Підтверджене замовлення не можна змінювати або видаляти.";

    public static void MapOrders(this WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/orders").WithTags("Orders");

        // GET списку
        group.MapGet("/", (IOrderStore store) =>
            TypedResults.Ok(store.List().Select(ToResponse).ToList()));

        // GET за id
        group.MapGet("/{id}", Results<Ok<OrderResponse>, NotFound>
            (string id, IOrderStore store) =>
                store.GetById(id) is { } order
                    ? TypedResults.Ok(ToResponse(order))
                    : TypedResults.NotFound());

        // POST: створює замовлення, повертає 201 з Location
        group.MapPost("/", Results<Created<OrderResponse>, ValidationProblem>
            (SaveOrderRequest request, IOrderStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return TypedResults.ValidationProblem(errors);

            Order order = Order.Create(Guid.NewGuid().ToString("N")[..8], request.Customer!);
            foreach (OrderLineRequest line in request.Lines!)
                order.AddLine(line.ProductId!, line.Name!, line.Price, line.Quantity);
            store.Add(order);

            return TypedResults.Created($"/api/orders/{order.Id}", ToResponse(order));
        });

        // PUT: замінює вміст чернетки, зберігає id і час створення
        group.MapPut("/{id}", Results<Ok<OrderResponse>, NotFound, ValidationProblem, ProblemHttpResult>
            (string id, SaveOrderRequest request, IOrderStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return TypedResults.ValidationProblem(errors);

            Order? existing = store.GetById(id);
            if (existing is null)
                return TypedResults.NotFound();
            if (existing.IsConfirmed)
                return TypedResults.Problem(ConfirmedDetail, statusCode: 409, title: ConflictTitle);

            var lines = request.Lines!
                .Select(l => new OrderLineDto(l.ProductId!, l.Name!, l.Price, l.Quantity))
                .ToList();
            Order replacement = Order.FromDto(
                new OrderDto(existing.Id, request.Customer!, false, lines, existing.CreatedAt));
            store.Update(replacement);

            return TypedResults.Ok(ToResponse(replacement));
        });

        // DELETE: видаляє лише чернетку
        group.MapDelete("/{id}", Results<NoContent, NotFound, ProblemHttpResult>
            (string id, IOrderStore store) =>
        {
            Order? existing = store.GetById(id);
            if (existing is null)
                return TypedResults.NotFound();
            if (existing.IsConfirmed)
                return TypedResults.Problem(ConfirmedDetail, statusCode: 409, title: ConflictTitle);

            store.Remove(id);
            return TypedResults.NoContent();
        });

        // POST confirm: переводить замовлення в підтверджений стан (далі його не можна змінити)
        group.MapPost("/{id}/confirm", Results<Ok<OrderResponse>, NotFound, ProblemHttpResult>
            (string id, IOrderStore store) =>
        {
            Order? order = store.GetById(id);
            if (order is null)
                return TypedResults.NotFound();
            try
            {
                order.Confirm();
            }
            catch (Core.DomainException ex)
            {
                return TypedResults.Problem(ex.Message, statusCode: 409, title: ConflictTitle);
            }
            store.Update(order);
            return TypedResults.Ok(ToResponse(order));
        });

        // Додатковий маршрут: сума замовлення і валюта з конфігурації (розділ Orders:Currency)
        group.MapGet("/{id}/total", Results<Ok<OrderTotalResponse>, NotFound>
            (string id, IOrderStore store, IConfiguration config) =>
        {
            Order? order = store.GetById(id);
            if (order is null)
                return TypedResults.NotFound();

            string currency = config["Orders:Currency"] ?? "UAH";
            return TypedResults.Ok(new OrderTotalResponse(order.Id, order.Total, currency));
        });
    }

    private static OrderResponse ToResponse(Order order) => new(
        order.Id,
        order.CustomerId,
        order.CreatedAt,
        order.IsConfirmed,
        order.Lines.Select(l => new OrderLineResponse(l.ProductId, l.Name, l.Price, l.Quantity, l.Total)).ToList(),
        order.Total);
}

