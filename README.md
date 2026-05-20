# Trident — Inter-Service Transaction Demo

Демонстрація міжсерверної транзакції на .NET 9 з використанням MassTransit, RabbitMQ та gRPC.

## Архітектура

```
POST /transaction/start
        │
   [Service A]  ──── RabbitMQ ────►  [Service A Consumer]
        │        ──── RabbitMQ ────►  [Service B]
        │
        │   (Task.WhenAll — обидва паралельно)
        │
        └────── gRPC ────────────►  [Service C]
        │
        └──► 200 OK { success, serviceA, serviceB, serviceC }
```

**Service A** — REST API, orchestrator транзакції  
**Service B** — MassTransit worker (RabbitMQ consumer)  
**Service C** — gRPC server  

## Стек

- **.NET 9**
- **MassTransit 8** — абстракція над чергами повідомлень
- **RabbitMQ** — брокер повідомлень
- **gRPC** — синхронна міжсервісна комунікація

## Запуск через Docker Compose

```bash
docker compose up --build
```

Після запуску:
- REST API + Swagger: http://localhost:5001/swagger
- RabbitMQ Management: http://localhost:15672 (guest / guest)

### Тестовий запит

```bash
curl -X POST http://localhost:5001/transaction/start
```

Відповідь:

```json
{
  "correlationId": "...",
  "serviceA": true,
  "serviceB": true,
  "serviceC": true,
  "success": true
}
```

## Локальний запуск

Запустити RabbitMQ:

```bash
docker run -d -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

Запустити сервіси (кожен у окремому терміналі):

```bash
dotnet run --project ServiceC
dotnet run --project ServiceB
dotnet run --project ServiceA
```

## Структура проєкту

```
Trident/
├── Contracts/          # Shared message types (ServiceARequest/Response, ServiceBRequest/Response)
├── ServiceA/
│   ├── Controllers/    # TransactionController — REST endpoint + orchestration
│   ├── Consumers/      # ServiceAConsumer — MassTransit RabbitMQ consumer
│   └── Program.cs      # MassTransit + gRPC client setup
├── ServiceB/
│   ├── Consumers/      # ServiceBConsumer — MassTransit RabbitMQ consumer
│   └── Program.cs
├── ServiceC/
│   ├── Protos/         # service_c.proto — gRPC contract
│   ├── Services/       # ServiceCGrpcService — gRPC server implementation
│   └── Program.cs
└── docker-compose.yml
```

## Як працює транзакція

1. `POST /transaction/start` — Service A генерує `CorrelationId` і починає транзакцію
2. **Async via RabbitMQ** — паралельно надсилає `ServiceARequest` і `ServiceBRequest` через MassTransit; чекає обидві відповіді через `Task.WhenAll`
3. **Sync via gRPC** — після отримання булевих результатів від A і B викликає `ServiceCGrpc.Process`
4. Повертає агрегований результат клієнту
