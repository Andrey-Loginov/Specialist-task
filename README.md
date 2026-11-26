# Specialist Training Center API

Тестовое задание на ASP.NET Core Web API (.NET 8): расчёт скидок на курсы и отказоустойчивая обработка заявок на обратный звонок.

## Реализовано

- `DiscountCalculator` рассчитывает итоговую стоимость по каждому курсу:
  - 20% для курса, который стартует менее чем через 5 дней;
  - 30% для выпускника;
  - скидки не складываются, выбирается максимальная.
- `POST /api/leads` принимает имя, телефон, email и тип клиента.
- Основной почтовый сервис намеренно выбрасывает исключение.
- После сбоя заявка отправляется в резервный InMemory-сервис:
  - `LegalEntity` → `specialist.corp@yandex.ru`;
  - `Individual` → `specialist.ufl@yandex.ru`.
- Контроллер возвращает `200 OK`, если резервная отправка прошла успешно.
- Валидация DTO выполняется встроенным механизмом `[ApiController]` и DataAnnotations.

## Запуск

```bash
dotnet restore
dotnet run --project src/Specialist.Api
```

Пример запроса:

```bash
curl -X POST http://localhost:5000/api/leads \
  -H "Content-Type: application/json" \
  -d '{
    "name": "ООО Пример",
    "phone": "+7 999 123-45-67",
    "email": "contact@example.ru",
    "clientType": "LegalEntity"
  }'
```

Ожидаемый ответ:

```json
{
  "message": "Заявка принята."
}
```

## Тесты

```bash
dotnet test
```

Тесты проверяют границу правила «менее 5 дней», выбор максимальной скидки вместо сложения и резервную маршрутизацию заявки юридического лица.
