# Mini-CRM

Учебный backend-проект на ASP.NET Core, реализованный с использованием Clean Architecture и базовых принципов DDD.

## 🧱 Архитектура

Проект построен по принципам Clean Architecture:

- **Domain** — бизнес-логика (Entities, Value Objects, Aggregates)
- **Application** — use cases (Handlers, Commands)
- **Infrastructure** — EF Core, база данных, репозитории
- **API** — HTTP слой (Controllers, DTO)

## 📦 Основные сущности

- Customer — клиент
- Deal — сделка (aggregate root)
- Note — заметки внутри сделки

## ⚙️ Реализованные сценарии

- Создание сделки
- Изменение стадии сделки
- Добавление заметки к сделке

## 🛠 Стек технологий

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Clean Architecture
- DDD (частично)

## ▶️ Запуск

1. Применить миграции:

```bash
dotnet ef database update
```

2. Запустить API:

```bash
dotnet run --project API
```

## 💡 Особенности

- Бизнес-логика инкапсулирована в агрегатах
- "Тонкие" контроллеры без бизнес-логики
- Clean Architecture 
