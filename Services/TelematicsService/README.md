# TelematicsService

Сервис принимает HTTP-телеметрию от ESP32 / Wokwi, хранит историю пакетов в PostgreSQL и публикует `TelemetryReceived` в RabbitMQ через MassTransit.
Для автономного тестирования без Docker/PostgreSQL поддерживается режим `InMemory` (`--launch-profile http-inmemory`).

## Локальный запуск с PostgreSQL и RabbitMQ

1. Поднять инфраструктуру:

```powershell
docker compose up -d postgres rabbitmq
```

Если volume PostgreSQL уже существовал до добавления `carsharing_telematics`, создать базу вручную:

```powershell
docker compose exec postgres psql -U postgres -d Carsharing -c "CREATE DATABASE carsharing_telematics;"
```

2. Запустить API:

```powershell
dotnet run --project Services/TelematicsService/TelematicsService.Api/TelematicsService.Api.csproj --launch-profile http
```

API будет доступен на `http://0.0.0.0:5007` (локально `http://localhost:5007`, для Wokwi `http://host.wokwi.internal:5007`).

## Автономный запуск для Wokwi / ESP32 (без Docker и PostgreSQL)

```powershell
dotnet run --project Services/TelematicsService/TelematicsService.Api/TelematicsService.Api.csproj --launch-profile http-inmemory
```

В этом режиме автоматически создаётся тестовое устройство с ключом `esp32-test-001`, а события телеметрии выводятся в консоль без RabbitMQ.

## Docker запуск

```powershell
docker compose up --build -d postgres rabbitmq telematics-service
```

RabbitMQ management UI: `http://localhost:15672`, логин/пароль `guest`/`guest` по умолчанию.

## Минимальный тест API

Зарегистрировать устройство:

```powershell
curl -X POST http://localhost:5007/api/telematics/devices `
  -H "Content-Type: application/json" `
  -d "{\"deviceKey\":\"esp32-test-001\",\"name\":\"ESP32 Test Unit 1\",\"protocol\":\"HTTP\",\"carId\":null}"
```

Отправить телеметрию:

```powershell
curl -X POST http://localhost:5007/api/telematics/ingest/http `
  -H "Content-Type: application/json" `
  -H "X-Device-Key: esp32-test-001" `
  -d "{\"latitude\":53.9023,\"longitude\":27.5619,\"gpsSpeedKmh\":15.5,\"gpsFix\":true,\"satellites\":7,\"batteryVoltage\":12.6,\"canSpeedKmh\":15.0,\"ignitionOn\":true,\"gsmSignalLevel\":21}"
```

Получить команды для устройства (`Ping`, `OpenLock`, `CloseLock`, `UnlockDoors`, `LockDoors`, `EnableEngine`, `DisableEngine`, `GetState`, `SetTelemetryInterval`, `RequestDiagnostics`, `RebootDevice`):

```powershell
curl -X GET http://localhost:5007/api/telematics/device/commands/pending `
  -H "X-Device-Key: esp32-test-001"
```
