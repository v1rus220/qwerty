# Kinolog Platform API — тестове завдання

Міні-сервіс на **.NET 8 / ASP.NET Core Web API** для платформи кінологів: публікація карток
виводків (`Litter`) з урахуванням бонусного ліміту безкоштовних публікацій заводчика.

## Стек

- .NET 8, ASP.NET Core Web API
- Entity Framework Core 8 + **SQLite** (файл `kinolog.db` створюється автоматично при першому запуску)
- Swagger / OpenAPI (Swashbuckle) — для ручного тестування API
- Власні exceptions + глобальний middleware обробки помилок

## Структура проєкту

```
KinologPlatform.Api/
├── Controllers/
│   └── LittersController.cs        # тонкий контролер, вся логіка в сервісах
├── Models/
│   ├── Breeder.cs                  # допоміжна сутність (щоб BreederId мав реальний FK)
│   ├── Litter.cs
│   ├── LitterStatus.cs
│   ├── BreederBenefit.cs
│   └── AuditLog.cs
├── Dtos/
│   ├── LitterDto.cs
│   ├── PagedResultDto.cs
│   └── PublishResultDto.cs
├── Services/
│   ├── ILitterService.cs / LitterService.cs         # бізнес-логіка
│   └── INotificationService.cs / NotificationService.cs  # заглушка email
├── Exceptions/
│   └── ApiException.cs             # DomainException, NotFoundException, ForbiddenException
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Data/
│   └── AppDbContext.cs             # EF Core модель + seed data
└── Program.cs
```

## Запуск

```bash
cd KinologPlatform.Api
dotnet restore
dotnet run
```

За замовчуванням застосунок піднімається на `http://localhost:5000` (порт дивіться в консолі —
залежить від `launchSettings.json`). У Development-режимі доступний Swagger UI: `/swagger`.

База даних SQLite (`kinolog.db`) створюється автоматично через `Database.EnsureCreated()`
при старті, разом із seed-даними (див. нижче). Якщо хочете почати "з чистого аркуша" —
просто видаліть файл `kinolog.db` і перезапустіть застосунок.

> Примітка: код підготовлений і перевірений вручну "по буквах", але в середовищі, де я його
> писав, немає доступу до `nuget.org`, тож я не зміг тут виконати `dotnet build`/`dotnet run`
> наживо. Версії пакетів (EF Core 8.0.10, Swashbuckle 6.6.2) — стабільні релізи під .NET 8.
> Якщо після `dotnet restore` щось не збереться на вашій машині — напишіть, розберемо разом.

## Seed data

| Breeder | Ім'я                      | FreeLimit | UsedCount | Коментар                          |
|---------|---------------------------|-----------|-----------|------------------------------------|
| 1       | Тестовий заводчик Іванов  | 3         | 0         | має 3 доступні безкоштовні публікації |
| 2       | Заводчик Петренко         | 3         | 3         | ліміт вже вичерпано (для тесту помилки) |

| Litter Id | BreederId | Status    | Порода                  |
|-----------|-----------|-----------|-------------------------|
| 1         | 1         | Draft     | Німецька вівчарка       |
| 2         | 1         | Submitted | Лабрадор ретривер       |
| 3         | 1         | Approved  | Хаскі                   |
| 4         | 1         | Approved  | Джек-рассел-тер'єр      |
| 5         | 2         | Approved  | Корги                   |

## Ендпоінти

### `POST /api/litters/{litterId}/publish`

Заголовок `X-Breeder-Id` обов'язковий.

Правила:
1. Немає заголовка / не число → **400** `domain_error`.
2. Litter не знайдено → **404** `not_found`.
3. `litter.BreederId != X-Breeder-Id` (чужий Litter) → **403** `forbidden`.
4. `litter.Status != Approved` → **400** `domain_error`.
5. Якщо є вільний ліміт → інкремент `UsedCount`, статус → `Published`, запис в `AuditLog`
   ("Published for free") — усе в **одній транзакції** (`Database.BeginTransactionAsync`);
   після коміту — виклик `INotificationService` (імітація email, лог у консоль). Повертає **200**.
6. Якщо ліміту немає → статус НЕ змінюється, в `AuditLog` пишеться "Publish attempt failed -
   limits exceeded", клієнту повертається **400** `domain_error`.

**Приклади (curl):**

```bash
# Успішна безкоштовна публікація (litter 3 належить breeder 1, статус Approved, ліміт є)
curl -X POST http://localhost:5000/api/litters/3/publish -H "X-Breeder-Id: 1"

# Спроба опублікувати чужий litter (litter 5 належить breeder 2)
curl -X POST http://localhost:5000/api/litters/5/publish -H "X-Breeder-Id: 1"
# -> 403 forbidden

# Спроба опублікувати litter у неправильному статусі (litter 1 = Draft)
curl -X POST http://localhost:5000/api/litters/1/publish -H "X-Breeder-Id: 1"
# -> 400 domain_error

# Вичерпаний ліміт (breeder 2 має UsedCount == FreeLimit)
curl -X POST http://localhost:5000/api/litters/5/publish -H "X-Breeder-Id: 2"
# -> 400 domain_error, "Ліміт безкоштовних публікацій вичерпано."

# Без заголовка X-Breeder-Id
curl -X POST http://localhost:5000/api/litters/3/publish
# -> 400 domain_error
```

Формат помилки (однаковий для всіх типів помилок, генерується `ExceptionHandlingMiddleware`):

```json
{
  "error": {
    "code": "domain_error",
    "message": "Ліміт безкоштовних публікацій вичерпано.",
    "traceId": "0HN...."
  }
}
```

### `GET /api/litters`

Заголовок `X-Breeder-Id` обов'язковий. Query-параметри: `status` (опційно, значення enum
`Draft|Submitted|Approved|Published`), `pageNumber` (за замовчуванням 1), `pageSize`
(за замовчуванням 10, максимум 100).

```bash
curl http://localhost:5000/api/litters -H "X-Breeder-Id: 1"
curl "http://localhost:5000/api/litters?status=Approved" -H "X-Breeder-Id: 1"
curl "http://localhost:5000/api/litters?pageNumber=1&pageSize=2" -H "X-Breeder-Id: 1"
```

## Що я б доробив / // TODO (озвучено чесно, як просили в ТЗ)

- // TODO: інтеграційні тести (`WebApplicationFactory` + in-memory SQLite) на всі сценарії
  публікації та пагінації — заготовку (`public partial class Program`) я вже залишив у
  `Program.cs` саме для цього.
- // TODO: реальна авторизація (JWT) замість заголовка `X-Breeder-Id` — зараз це свідома
  імітація за умовою завдання.
- // TODO: FluentValidation або аналог для складніших правил валідації запитів, зараз
  валідація ручна в контролері/сервісі.
- // TODO: міграції EF Core (`dotnet ef migrations add InitialCreate`) замість
  `EnsureCreated()` — для продакшн-сценарію це дало б контрольовану еволюцію схеми БД.
- // TODO: rate limiting на `/publish`, щоб уникнути зловживань.
