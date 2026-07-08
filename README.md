# OrderManagement API

Учебный проект для производственной практики.

Проект представляет собой REST API приложение для учета клиентов и заказов.  
Приложение разработано на ASP.NET Core Web API с использованием Entity Framework Core и PostgreSQL.

## Репозиторий

Проект размещен в публичном GitHub-репозитории:

```text
https://github.com/tokisuze/OrderManagement

## Используемые технологии

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker
- Docker Compose
- Swagger
- xUnit
- FluentAssertions

## Функциональность

В приложении реализованы:

- создание, получение, редактирование и удаление клиентов;
- создание, получение, редактирование и удаление заказов;
- фильтрация клиентов по имени и фамилии;
- фильтрация заказов по клиенту, статусу и сумме;
- постраничный просмотр данных;
- получение отчетов по заказам;
- unit-тестирование основной логики приложения;
- запуск приложения через Docker Compose.

## Сущности базы данных

### Client

Клиент содержит следующие поля:

- Id
- FirstName
- LastName
- BirthDate

### Order

Заказ содержит следующие поля:

- Id
- Amount
- OrderDateTime
- Status
- ClientId

Один клиент может иметь несколько заказов.  
Один заказ принадлежит одному клиенту.

## Статусы заказа

В проекте используется перечисление `OrderStatus`:

```text
NotProcessed = 0
Cancelled = 1
Completed = 2
```

## API endpoints

```http
GET    /api/Clients
GET    /api/Clients/{id}
POST   /api/Clients
PUT    /api/Clients/{id}
DELETE /api/Clients/{id}

GET    /api/Orders
GET    /api/Orders/{id}
POST   /api/Orders
PUT    /api/Orders/{id}
DELETE /api/Orders/{id}

GET    /api/Reports/birthday-completed-orders
GET    /api/Reports/hourly-average-check
```

## Отчеты

### birthday-completed-orders

Возвращает сумму выполненных заказов по каждому клиенту, которые были сделаны в день рождения клиента.

Учитываются только заказы со статусом `Completed`.

### hourly-average-check

Возвращает список часов от 23 до 0 и средний чек выполненных заказов за каждый час.

Средний чек рассчитывается по формуле:

```text
Средний чек = сумма выполненных заказов / количество выполненных заказов
```

## Примеры запросов

### Создание клиента

```json
{
  "firstName": "Анатолий",
  "lastName": "Селеонов",
  "birthDate": "2004-05-15T00:00:00Z"
}
```

### Создание заказа

```json
{
  "amount": 2500,
  "orderDateTime": "2026-07-08T14:00:00Z",
  "status": 2,
  "clientId": 1
}
```

### Создание заказа в день рождения клиента

Такой заказ используется для проверки отчета `birthday-completed-orders`.

```json
{
  "amount": 5000,
  "orderDateTime": "2026-05-15T12:00:00Z",
  "status": 2,
  "clientId": 1
}
```

## Запуск локально

Перед запуском необходимо установить:

- .NET 8 SDK;
- PostgreSQL;
- dotnet-ef.

Пример строки подключения находится в файле:

```text
src/OrderManagement.Api/appsettings.json
```

Пример строки подключения:

```text
Host=localhost;Port=5433;Database=order_management_db;Username=postgres;Password=postgres
```

Перейти в папку API:

```powershell
cd src/OrderManagement.Api
```

Применить миграции:

```powershell
dotnet ef database update
```

Запустить проект:

```powershell
dotnet run
```

Swagger будет доступен по адресу:

```text
http://localhost:5046/swagger
```

## Запуск через Docker

Из корня проекта выполнить:

```powershell
docker compose up --build
```

Swagger будет доступен по адресу:

```text
http://localhost:8081/swagger
```

Для применения миграций к базе данных в Docker:

```powershell
cd src/OrderManagement.Api
dotnet ef database update --connection "Host=localhost;Port=5434;Database=order_management_db;Username=postgres;Password=postgres"
```

## Запуск тестов

Из корня проекта выполнить:

```powershell
dotnet test
```

В проекте реализовано 5 unit-тестов:

- создание клиента;
- получение клиента по Id;
- создание заказа;
- фильтрация заказов по статусу;
- удаление заказа.

## Структура проекта

```text
OrderManagement
│
├── src
│   └── OrderManagement.Api
│       ├── Controllers
│       ├── Data
│       ├── Dtos
│       ├── Models
│       ├── Migrations
│       ├── Dockerfile
│       ├── Program.cs
│       └── appsettings.json
│
├── tests
│   └── OrderManagement.Tests
│       └── ControllerTests.cs
│
├── docker-compose.yml
├── OrderManagement.sln
├── .gitignore
└── README.md
```

## Основные команды

Сборка проекта:

```powershell
dotnet build
```

Запуск тестов:

```powershell
dotnet test
```

Запуск API локально:

```powershell
cd src/OrderManagement.Api
dotnet run
```

Создание миграции:

```powershell
dotnet ef migrations add MigrationName
```

Применение миграций:

```powershell
dotnet ef database update
```

Запуск через Docker:

```powershell
docker compose up --build
```

Остановка Docker-контейнеров:

```powershell
docker compose down
```

Остановка Docker-контейнеров с удалением volume:

```powershell
docker compose down -v
```

## Описание выполненной работы

В рамках проекта была спроектирована база данных для хранения информации о клиентах и заказах.  
Были реализованы две связанные сущности: `Client` и `Order`.

Для работы с данными разработано REST API приложение на ASP.NET Core Web API.  
Доступ к базе данных выполняется через Entity Framework Core.

Для клиентов и заказов реализованы CRUD-операции:

- получение списка записей;
- получение записи по Id;
- создание записи;
- редактирование записи;
- удаление записи.

Также реализованы фильтрация и постраничный просмотр данных.

Для получения аналитической информации реализованы две SQL-функции:

- `get_birthday_completed_orders`;
- `get_hourly_average_check`.

Для проверки работоспособности приложения были разработаны unit-тесты с использованием xUnit и FluentAssertions.

Дополнительно была подготовлена контейнеризация приложения с использованием Docker и Docker Compose.