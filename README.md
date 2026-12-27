# Система учёта заявок пользователей

## Стек
- C# 12, .NET 8
- ASP.NET Core Web API
- System.Text.Json
- WPF (MVVM)

## Запуск
1. Запустить API: `dotnet run --project src/RequestTracker.Api`
2. Запустить UI: `dotnet run --project src/RequestTracker.UI`
3. Открыть Swagger: https://localhost:5001/swagger

## API
- GET /api/requests
- GET /api/requests/{id}
- POST /api/requests
- PUT /api/requests/{id}
- PUT /api/requests/{id}/status
- DELETE /api/requests/{id}

## Хранение
Файл `src/RequestTracker.Repositories/Data/requests.json`