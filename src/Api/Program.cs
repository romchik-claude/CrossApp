using Api.Endpoints;
using Core.Abstractions;
using Core.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    // Без змінної середовища за замовчуванням Development; з CROSSAPP-установкою Production береться звідси.
    EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
// Сховище реєструємо в DI один раз (Singleton); маршрути отримують його параметром.
builder.Services.AddSingleton<IOrderStore>(new InMemoryOrderStore());

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
    bool badRequest = feature?.Error is BadHttpRequestException;
    context.Response.StatusCode = badRequest ? 400 : 500;
    context.Response.ContentType = "application/problem+json";
    await context.Response.WriteAsJsonAsync(new Microsoft.AspNetCore.Mvc.ProblemDetails
    {
        Status = context.Response.StatusCode,
        Title = badRequest ? "Некоректне тіло запиту." : "Внутрішня помилка сервера."
    });
}));
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();          // документ: /openapi/v1.json
    app.MapScalarApiReference(); // інтерфейс: /scalar/v1
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapOrders();

app.Run();


