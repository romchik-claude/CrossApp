# CrossApp

Наскрізний проєкт з крос-платформного програмування.

Предметна область: Замовлення.
Сутності: Customer (клієнт), Product (товар), Order (замовлення), OrderLine (рядок замовлення).
Призначення: оформлення замовлень і підрахунок сум.

## Запуск

dotnet build
dotnet run --project src/Cli

## Середовище

.NET SDK 10.0.401, Windows 10 x64

## Публікація self-contained

| RID       | Розмір publish |
| --------- | -------------- |
| win-x64   | 76.68 МБ       |
| linux-x64 | 78.79 МБ       |

Linux-x64 більший на ~2 МБ через відмінності у системних бібліотеках.

я захичаю лабораторну

## Режими публікації

| RID       | Режим               | Розмір   | Потрібен runtime |
| --------- | ------------------- | -------- | ---------------- |
| win-x64   | self-contained      | 76.85 МБ | ні               |
| win-x64   | framework-dependent | 0.19 МБ  | так (.NET 10)    |
| linux-x64 | self-contained      | 78.81 МБ | ні               |

## Структура Core на семестр

- Core/Dto/ – record-типи формату даних (тиждень 3)
- Core/Domain/ – сутності з поведінкою та інваріантами (тиждень 4)
- Core/Storage/ – реалізації сховищ (тиждень 5)

## Доменна модель (тиждень 4)

Сутності Order (замовлення) і OrderLine (рядок замовлення) у Core/Domain. Records з Core/Dto лишаються форматом даних: мапінг через ToDto / FromDto.

Інваріанти:

- Номер замовлення і ідентифікатор клієнта не порожні (ArgumentException, Order.Create)
- Ідентифікатор і назва товару в рядку не порожні (ArgumentException, OrderLine.Create)
- Кількість у рядку більша за нуль (ArgumentException, OrderLine.Create)
- Ціна не від'ємна (ArgumentException, OrderLine.Create)
- Не можна додавати рядки до підтвердженого замовлення (InvalidOperationException, Order.AddLine)
- Не можна підтвердити порожнє замовлення (InvalidOperationException, Order.Confirm)
- Не можна підтвердити замовлення двічі (InvalidOperationException, Order.Confirm)
- FromDto проходить ті самі перевірки, бо відновлює замовлення через Create, AddLine і Confirm

## Режими запуску Cli

- dotnet run --project src/Cli : лаба 4, доменна модель (успіх і порушення інваріантів)
- dotnet run --project src/Cli -- env : лаба 2, інформація про середовище
- dotnet run --project src/Cli -- data/sample.csv : лаба 3, імпорт (також sample.json і mixed.csv)


## Сервісний шар (тиждень 5)

Контракт сховища: IOrderStore (Core/Abstractions). Операції: List, GetById, Add, Update.
Remove навмисно відсутній: замовлення скасовують, а не видаляють.

Реалізації сховища (Core/Storage):
- InMemoryOrderStore: словник у пам'яті, стартові дані з SampleData.Orders()
- FileOrderStore: кеш у пам'яті, файл data/orders.json у каталозі збірки, запис після кожної зміни

Сервіс: OrderService (Core/Services). Приймає IOrderStore через конструктор.
Операції: CreateOrder, Register, AddLine, Confirm, All, Find.

Composition root: Cli/Program.cs. Тут створюються конкретні класи.
Microsoft.Extensions.DependencyInjection не використовується (з'явиться на тижні 10).

## Режими запуску Cli

- dotnet run --project src/Cli : лаба 5, сховище в пам'яті
- dotnet run --project src/Cli -- --file : лаба 5, сховище у файлі
- dotnet run --project src/Cli -- domain : лаба 4, доменна модель
- dotnet run --project src/Cli -- env : лаба 2, інформація про середовище
- dotnet run --project src/Cli -- data/sample.csv : лаба 3, імпорт

## Додаткові завдання лаби 5

- CachingOrderStore: декоратор, що кешує читання, записи скидають кеш. Запуск: --cache
- Пошук за умовою: IOrderStore.Find(Func<Order, bool>), сервіс передає умову сховищу без кешу
- StoreFactory (Cli): вибір сховища за аргументами, Program.cs не створює класи

## Події (лаба 6)

- Core/Events: OrderChangeKind (OrderCreated, LineAdded, OrderConfirmed) і OrderChangedEventArgs.
- OrderService.Changed: подія, яка піднімається після успішної зміни. Відмови подій не викликають.
- Підписники в Cli: журнал (консоль і logs\app.log) і лічильник. Відписка через -=.
- Пошук за умовою через делегат Func<Order, bool>.

Запуск: dotnet run --project src/Cli -- events

## Звіти (лаба 7)

Запит Where, Select, GroupBy будується в момент оголошення, але виконується лише під час перебирання: foreach, ToList або Count. Тому query.Count() до і після додавання ORD-TMP1 дає різні числа: 4 і 5, бо запит бачить поточний стан джерела. ToList фіксує результат у знімку, і подальші зміни джерела його вже не змінюють. Звіти живуть у Core/Reports, повертають DTO (OrderReportLine, GroupSummary) і не знають про консоль.

## Додаткові завдання лаби 7

- Join і GroupJoin: CustomersWithOrders і OrdersWithNames з'єднують замовлення з клієнтами.
- TopBy: власний метод-розширення, який використовують TopOrders і TopCustomers.
- Синтаксис запитів: ByStatusQuery (from, group, into) поруч із методним ByStatus.
- Бенчмарк (report-bench): порівняння варіантів з ToList у середині ланцюжка і без нього на 100 000 замовлень.

## Асинхронний імпорт і тести (лаба 8)

- Тести: dotnet test (проєкт tests/Core.Tests, посилається лише на Core).
- Імпорт замовлень: dotnet run --project src/Cli -- import data\orders-import.json
- Пошкоджені дані: dotnet run --project src/Cli -- import data\orders-bad.json (показує DomainException з номером запису).
- Скасування: запустіть імпорт і натисніть Ctrl+C, очікуємо "Імпорт скасовано.".
- Винятки: DomainException для порушень бізнес-правил, ArgumentException для некоректних аргументів.

## Конфігурація (лаба 9)

Профілі: Development (за замовчуванням, рівень логу Debug) і Production (рівень Warning). Профіль задається змінною CROSSAPP_ENVIRONMENT.

| Ключ | Змінна середовища | За замовчуванням |
|---|---|---|
| Storage:DataPath | CROSSAPP_Storage__DataPath | data |
| Storage:FileName | CROSSAPP_Storage__FileName | orders.json |
| Orders:Currency | CROSSAPP_Orders__Currency | UAH |
| Logging:MinimumLevel | CROSSAPP_Logging__MinimumLevel | Information |
| Integration:ApiKey | CROSSAPP_Integration__ApiKey (або user-secrets) | не задано |
| CROSSAPP_DATA_PATH | (проста змінна, перекриває Storage:DataPath) | |

PowerShell: $env:CROSSAPP_DATA_PATH = "C:\Temp\data"
bash: CROSSAPP_DATA_PATH=/tmp/data dotnet run --project src/Cli -- export

Команди: config (показати налаштування), export (записати колекцію в JSON), import, stream, report-*.

## Web API (лаба 10)

Запуск (порт фіксований, Development за замовчуванням):

    dotnet run --project src/Api --urls http://localhost:5080

Документація: http://localhost:5080/scalar/v1 (документ: /openapi/v1.json). У Production ці адреси недоступні.

Приклади (PowerShell, curl.exe):

    curl.exe -i -X POST http://localhost:5080/api/orders -H "Content-Type: application/json" -d "@order.json"
    curl.exe -i http://localhost:5080/api/orders/{id}
    curl.exe -i http://localhost:5080/api/orders/{id}/total
    curl.exe -i -X DELETE http://localhost:5080/api/orders/{id}

Маршрути: GET /api/orders, GET /api/orders/{id}, POST /api/orders, PUT /api/orders/{id}, DELETE /api/orders/{id}, GET /api/orders/{id}/total.
Помилки: 400 з переліком полів (ValidationProblemDetails), 404 для відсутнього запису, 409 для зміни або видалення підтвердженого замовлення.
