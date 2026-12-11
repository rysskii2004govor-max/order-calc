# OrderCalc

Учебный проект (лабораторная работа №4): расчёт и оформление заказа интернет-магазина
со скидками, конвертацией валют, сохранением и уведомлением менеджера.

## Структура

| Проект | Назначение |
|---|---|
| `src/OrderCalc.Core` | бизнес-логика: `Product`, `OrderItem`, `Order`, `DiscountCalculator`, `FixedRateCurrencyConverter`, `InMemoryOrderRepository`, `OrderService` и интерфейсы `ICurrencyConverter`, `IOrderRepository`, `INotificationSender` |
| `src/OrderCalc.App` | консольное приложение (демо и режим `--bench`) |
| `tests/OrderCalc.Tests` | модульные тесты xUnit + Moq, покрытие coverlet.collector |

## Команды

```
dotnet build
dotnet test --collect:"XPlat Code Coverage"
dotnet run --project src/OrderCalc.App
dotnet run --project src/OrderCalc.App -c Release -- --bench 200000
```

Отчёт о покрытии в HTML:

```
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:coverage-report
```

## CI

`.github/workflows/ci.yml` — сборка, тесты и проверка покрытия 100 % на каждый push и pull request.
Слияние в `main` при ошибках запрещено правилом защиты ветки (Settings → Branches →
Require status checks to pass: `build-and-test`).
