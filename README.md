# Warehouse API

REST API склада на C# и ASP.NET Core (.NET 8). PostgreSQL хранит товары и историю приходов и отгрузок. Swagger позволяет работать с API через браузер.

## Запуск

Установите Docker с работающим Docker Engine и Docker Compose. Из корня проекта выполните

```bash
docker compose up --build -d
docker compose logs -f api
```

Swagger доступен по адресу http://localhost:8080/swagger . Проверка состояния — http://localhost:8080/health .

Остановка

```bash
docker compose down
```

Данные сохраняются в томе PostgreSQL. Команда `docker compose down -v` удаляет том вместе с данными.

## API

| Метод | Путь | Назначение |
|---|---|---|
| GET | /api/products | Список товаров |
| POST | /api/products | Создать товар с нулевым остатком |
| GET | /api/products/{id} | Получить товар |
| POST | /api/products/{id}/movements | Провести приход или отгрузку |
| GET | /api/products/{id}/movements | История операций |

Создание товара

```bash
curl -X POST http://localhost:8080/api/products \
  -H 'Content-Type: application/json' \
  -d '{"name":"Кабель","sku":"CB-001"}'
```

Подставьте `id` из ответа вместо `PRODUCT_ID`.

```bash
curl -X POST http://localhost:8080/api/products/PRODUCT_ID/movements \
  -H 'Content-Type: application/json' \
  -d '{"kind":"Receipt","quantity":20}'
```

Для отгрузки используйте `"kind":"Shipment"`. Количество должно быть положительным. При нехватке товара API возвращает 409. Артикулы уникальны и приводятся к верхнему регистру.

## Четыре паттерна

1. **Repository** — `Data/ProductRepository.cs` скрывает обращения к Entity Framework Core за интерфейсом `IProductRepository`.
2. **Strategy** — `Services/MovementStrategies.cs` содержит отдельные алгоритмы прихода и отгрузки.
3. **Factory** — `MovementStrategyFactory` выбирает стратегию по типу операции.
4. **Observer** — `MovementNotifier` уведомляет подписчиков после сохранения операции. `LoggingMovementObserver` пишет событие в журнал.

## Устройство

- `Warehouse.Api/Program.cs` — маршруты, регистрация зависимостей и обработка ошибок.
- `Warehouse.Api/Domain` — модели и запросы.
- `Warehouse.Api/Data` — контекст базы и репозиторий.
- `Warehouse.Api/Services` — складская логика и паттерны.

Обновление остатка и запись операции сохраняются одним вызовом EF Core. При одновременном изменении товара используется оптимистическая проверка версии. Уведомления выполняются в памяти после сохранения и не гарантируют доставку при сбое процесса.

## Для разработки

При наличии .NET 8 SDK и доступного PostgreSQL можно задать переменную `ConnectionStrings__Warehouse` и выполнить `dotnet run --project Warehouse.Api`. При первом запуске схема создаётся через EnsureCreated. Для дальнейшего развития проекта стоит перейти на миграции EF Core.

Пароль в Compose предназначен для локальной разработки. Для публичного развёртывания нужны отдельные секреты, аутентификация и настройка доступа.
