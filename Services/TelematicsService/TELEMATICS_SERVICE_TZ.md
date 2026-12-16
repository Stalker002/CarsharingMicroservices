# Техническое задание: Telematics Service для тестирования микроконтроллера

## 1. Назначение

Разработать микросервис `TelematicsService` для приема, хранения и проверки телеметрии от бортового микроконтроллера автомобиля.

Первый практический результат сервиса - дать возможность протестировать ESP32 с GPS-модулем и сетевым подключением без ожидания полной готовности остальных микросервисов.

Сервис должен соответствовать плану перехода на микросервисы:

- владеть своим кодом, настройками, базой данных и миграциями;
- не менять напрямую данные поездок, счетов, штрафов и автомобилей в чужих базах;
- передавать важные изменения другим сервисам через события;
- принимать данные от микроконтроллера и отправлять команды на устройство.

## 2. Цели MVP

MVP нужен для демонстрации и отладки физического устройства.

В MVP должно быть возможно:

- зарегистрировать тестовое телематическое устройство;
- привязать устройство к автомобилю по `carId`;
- принять telemetry packet от ESP32;
- сохранить координаты, скорость, состояние GPS, уровень сигнала и диагностические данные;
- увидеть последние данные по устройству и автомобилю через REST API;
- проверить heartbeat устройства;
- создать команду для устройства и получить ее микроконтроллером;
- опубликовать доменное событие о новой телеметрии для дальнейшей интеграции с `CarService`, `TripService` и `Fine/ViolationService`.

## 3. Границы сервиса

`TelematicsService` отвечает за:

- учет телематических устройств;
- прием телеметрии;
- хранение истории телеметрии;
- хранение последнего состояния устройства;
- heartbeat и online/offline статус;
- прием диагностических данных;
- очередь команд для микроконтроллера;
- публикацию событий в брокер сообщений.

`TelematicsService` не отвечает за:

- создание и завершение поездок;
- расчет стоимости поездки;
- создание штрафов;
- изменение статуса автомобиля;
- авторизацию клиентов мобильного приложения;
- хранение полной карточки автомобиля.

## 4. Технологический стек

Базовый стек должен совпадать с остальными сервисами проекта:

- `.NET 9` или версия .NET, используемая в текущих сервисах;
- `ASP.NET Core Web API`;
- `PostgreSQL`;
- `EF Core`;
- `RabbitMQ` для событий между микросервисами;
- `Docker` и `docker-compose`;
- `Swagger/OpenAPI` для ручного тестирования;
- `Serilog` или стандартный structured logging.

Для связи с микроконтроллером:

- MVP: `HTTP POST`, потому что его проще проверить на ESP32 и через Postman/curl;
- следующий этап: `MQTT` через отдельный broker, topic `cars/{carId}/telemetry` или `devices/{deviceId}/telemetry`.

## 5. Архитектура проекта

Рекомендуемая структура:

```text
Services/
  TelematicsService/
    TelematicsService.slnx
    TelematicsService.Api/
    TelematicsService.Application/
    TelematicsService.Domain/
    TelematicsService.Infrastructure/
```

Если сервис пока остается одним ASP.NET Core проектом, нужно все равно разделить папки логически:

```text
TelematicsService/
  Controllers/
  Domain/
  Infrastructure/
  Contracts/
  Options/
  Migrations/
```

## 6. Основные сущности

### 6.1. TelematicsDevice

Устройство, установленное в автомобиле.

Поля:

| Поле | Тип | Описание |
| --- | --- | --- |
| `Id` | `Guid` | Внутренний идентификатор устройства. |
| `DeviceKey` | `string` | Уникальный ключ устройства, известный микроконтроллеру. |
| `CarId` | `Guid?` | Идентификатор автомобиля из `CarService`. |
| `Name` | `string?` | Человекочитаемое имя, например `ESP32 Test Unit 1`. |
| `Protocol` | `string` | `HTTP` или `MQTT`. |
| `Status` | `string` | `Active`, `Disabled`, `Maintenance`. |
| `LastSeenAtUtc` | `DateTime?` | Время последнего пакета или heartbeat. |
| `CreatedAtUtc` | `DateTime` | Дата создания. |
| `UpdatedAtUtc` | `DateTime?` | Дата последнего изменения. |

Ограничения:

- `DeviceKey` уникален;
- `CarId` может быть пустым для стендового устройства;
- одно устройство не должно быть привязано к нескольким автомобилям.

### 6.2. TelemetryPacket

Сырой и нормализованный пакет телеметрии.

Поля:

| Поле | Тип | Описание |
| --- | --- | --- |
| `Id` | `Guid` | Идентификатор записи. |
| `DeviceId` | `Guid` | Ссылка на устройство. |
| `CarId` | `Guid?` | Автомобиль, если устройство привязано. |
| `DeviceTimestampUtc` | `DateTime?` | Время на устройстве/GPS. |
| `ReceivedAtUtc` | `DateTime` | Время приема на backend. |
| `Latitude` | `double?` | Широта. |
| `Longitude` | `double?` | Долгота. |
| `GpsSpeedKmh` | `decimal?` | Скорость по GPS. |
| `HeadingDegrees` | `decimal?` | Направление движения. |
| `AltitudeMeters` | `decimal?` | Высота. |
| `Satellites` | `int?` | Количество GPS-спутников. |
| `Hdop` | `decimal?` | Точность GPS. |
| `GpsFix` | `bool` | Есть ли GPS fix. |
| `BatteryVoltage` | `decimal?` | Напряжение питания устройства или автомобиля. |
| `FuelLevelPercent` | `decimal?` | Уровень топлива, если доступен. |
| `OdometerKm` | `decimal?` | Пробег, если доступен. |
| `GsmSignalLevel` | `int?` | Уровень сигнала GSM/Wi-Fi. |
| `CanSpeedKmh` | `decimal?` | Скорость из CAN, если доступна. |
| `IgnitionOn` | `bool?` | Зажигание включено. |
| `RawPayloadJson` | `jsonb` | Исходный пакет для отладки. |

### 6.3. DeviceState

Последнее состояние устройства для быстрых запросов.

Поля:

| Поле | Тип | Описание |
| --- | --- | --- |
| `DeviceId` | `Guid` | Идентификатор устройства. |
| `CarId` | `Guid?` | Автомобиль. |
| `LastTelemetryPacketId` | `Guid?` | Последний принятый пакет. |
| `LastLatitude` | `double?` | Последняя широта. |
| `LastLongitude` | `double?` | Последняя долгота. |
| `LastSpeedKmh` | `decimal?` | Последняя скорость. |
| `GpsFix` | `bool` | Последний GPS fix. |
| `IsOnline` | `bool` | Онлайн-статус. |
| `LastSeenAtUtc` | `DateTime?` | Последний контакт. |
| `UpdatedAtUtc` | `DateTime` | Обновление состояния. |

### 6.4. DeviceCommand

Команда от backend к ESP32.

Поля:

| Поле | Тип | Описание |
| --- | --- | --- |
| `Id` | `Guid` | Идентификатор команды. |
| `DeviceId` | `Guid` | Устройство-получатель. |
| `Type` | `string` | Тип команды. |
| `PayloadJson` | `jsonb` | Параметры команды. |
| `Status` | `string` | `Pending`, `Delivered`, `Acknowledged`, `Failed`, `Expired`. |
| `CreatedAtUtc` | `DateTime` | Дата создания. |
| `DeliveredAtUtc` | `DateTime?` | Когда устройство забрало команду. |
| `AcknowledgedAtUtc` | `DateTime?` | Когда устройство подтвердило выполнение. |
| `ExpiresAtUtc` | `DateTime?` | Срок действия. |

Минимальные типы команд:

- `Ping`;
- `OpenLock`;
- `CloseLock`;
- `SetTelemetryInterval`;
- `RequestDiagnostics`;
- `RebootDevice`.

## 7. REST API для MVP

### 7.1. Регистрация устройства

`POST /api/telematics/devices`

Запрос:

```json
{
  "deviceKey": "esp32-test-001",
  "name": "ESP32 Test Unit 1",
  "protocol": "HTTP",
  "carId": "00000000-0000-0000-0000-000000000000"
}
```

Ответ `201 Created`:

```json
{
  "id": "4f4a27a8-6b55-4e17-8a46-8b76d1b7d6e1",
  "deviceKey": "esp32-test-001",
  "carId": null,
  "status": "Active"
}
```

### 7.2. Привязка устройства к автомобилю

`PUT /api/telematics/devices/{deviceId}/car`

Запрос:

```json
{
  "carId": "a58d3f69-b78d-45bb-9442-0d1e8a996f8d"
}
```

### 7.3. Прием телеметрии от ESP32

`POST /api/telematics/ingest/http`

Заголовки:

```http
X-Device-Key: esp32-test-001
X-Packet-Id: 000001
```

Минимальный запрос:

```json
{
  "deviceTimestampUtc": "2026-05-24T12:00:00Z",
  "latitude": 53.9023,
  "longitude": 27.5619,
  "gpsSpeedKmh": 42.5,
  "headingDegrees": 135.0,
  "altitudeMeters": 220.0,
  "satellites": 8,
  "hdop": 1.2,
  "gpsFix": true,
  "batteryVoltage": 12.4,
  "gsmSignalLevel": 21,
  "ignitionOn": true
}
```

Ответ `202 Accepted`:

```json
{
  "accepted": true,
  "packetId": "6dcf2b8b-0c0e-43e4-9f0b-9e60d18c0975",
  "receivedAtUtc": "2026-05-24T12:00:02Z"
}
```

Правила обработки:

- если `X-Device-Key` не найден, вернуть `401 Unauthorized` или `404 Not Found`;
- если устройство `Disabled`, вернуть `403 Forbidden`;
- если координаты вне диапазона, вернуть `400 Bad Request`;
- если GPS fix отсутствует, пакет все равно сохранить, но координаты могут быть `null`;
- обновить `DeviceState`;
- обновить `LastSeenAtUtc`;
- опубликовать событие `TelemetryReceived`.

### 7.4. Heartbeat

`POST /api/telematics/heartbeat`

Заголовок:

```http
X-Device-Key: esp32-test-001
```

Запрос:

```json
{
  "deviceTimestampUtc": "2026-05-24T12:00:00Z",
  "firmwareVersion": "0.1.0",
  "uptimeSeconds": 120,
  "freeHeapBytes": 184320,
  "gsmSignalLevel": 20
}
```

Ответ:

```json
{
  "ok": true,
  "serverTimeUtc": "2026-05-24T12:00:02Z"
}
```

### 7.5. Получение последнего состояния

`GET /api/telematics/devices/{deviceId}/state`

`GET /api/telematics/cars/{carId}/state`

Ответ:

```json
{
  "deviceId": "4f4a27a8-6b55-4e17-8a46-8b76d1b7d6e1",
  "carId": "a58d3f69-b78d-45bb-9442-0d1e8a996f8d",
  "isOnline": true,
  "lastSeenAtUtc": "2026-05-24T12:00:02Z",
  "lastLatitude": 53.9023,
  "lastLongitude": 27.5619,
  "lastSpeedKmh": 42.5,
  "gpsFix": true
}
```

### 7.6. История телеметрии

`GET /api/telematics/devices/{deviceId}/packets?fromUtc=2026-05-24T00:00:00Z&toUtc=2026-05-25T00:00:00Z&page=1&pageSize=50`

Требования:

- фильтр по устройству;
- фильтр по автомобилю;
- фильтр по периоду;
- пагинация;
- сортировка по `ReceivedAtUtc desc`.

### 7.7. Создание команды

`POST /api/telematics/devices/{deviceId}/commands`

Запрос:

```json
{
  "type": "SetTelemetryInterval",
  "payload": {
    "intervalSeconds": 10
  },
  "expiresAtUtc": "2026-05-24T13:00:00Z"
}
```

### 7.8. Получение команд микроконтроллером

`GET /api/telematics/device/commands/pending`

Заголовок:

```http
X-Device-Key: esp32-test-001
```

Ответ:

```json
[
  {
    "id": "71190b3d-355f-49c2-9b17-889899c333c2",
    "type": "SetTelemetryInterval",
    "payload": {
      "intervalSeconds": 10
    }
  }
]
```

После выдачи команды статус меняется на `Delivered`.

### 7.9. Подтверждение команды

`POST /api/telematics/device/commands/{commandId}/ack`

Заголовок:

```http
X-Device-Key: esp32-test-001
```

Запрос:

```json
{
  "success": true,
  "message": "Telemetry interval changed"
}
```

## 8. События RabbitMQ

### 8.1. TelemetryReceived

Публикуется после успешного приема пакета.

```json
{
  "eventId": "c753adf3-08e4-48ef-8657-00a3ec0ef3fa",
  "occurredAtUtc": "2026-05-24T12:00:02Z",
  "deviceId": "4f4a27a8-6b55-4e17-8a46-8b76d1b7d6e1",
  "carId": "a58d3f69-b78d-45bb-9442-0d1e8a996f8d",
  "latitude": 53.9023,
  "longitude": 27.5619,
  "speedKmh": 42.5,
  "gpsFix": true
}
```

Потребители:

- `CarService` может обновить текущую позицию автомобиля;
- `TripService` может использовать координаты активной поездки;
- `Fine/ViolationService` в будущем может анализировать нарушения.

### 8.2. DeviceOnlineStatusChanged

Публикуется при смене online/offline.

```json
{
  "eventId": "b5dd637e-5395-45aa-af6d-eb44f03f07b9",
  "occurredAtUtc": "2026-05-24T12:05:00Z",
  "deviceId": "4f4a27a8-6b55-4e17-8a46-8b76d1b7d6e1",
  "carId": "a58d3f69-b78d-45bb-9442-0d1e8a996f8d",
  "isOnline": false
}
```

### 8.3. DangerousDrivingDetected

На MVP событие можно не реализовывать. Для расширения:

```json
{
  "eventId": "6a73aef0-57e8-41eb-bf21-fd476e877aec",
  "occurredAtUtc": "2026-05-24T12:10:00Z",
  "deviceId": "4f4a27a8-6b55-4e17-8a46-8b76d1b7d6e1",
  "carId": "a58d3f69-b78d-45bb-9442-0d1e8a996f8d",
  "type": "Speeding",
  "speedKmh": 95.0,
  "limitKmh": 60.0
}
```

## 9. MQTT этап после MVP

После проверки HTTP-канала добавить MQTT broker.

Рекомендуемые topics:

```text
devices/{deviceId}/telemetry
devices/{deviceId}/heartbeat
devices/{deviceId}/commands
devices/{deviceId}/commands/{commandId}/ack
cars/{carId}/telemetry
```

Требования:

- broker в `docker-compose`;
- авторизация устройства по логину/паролю или client certificate;
- QoS 1 для telemetry и commands;
- сохранение той же модели данных, что и для HTTP;
- единый application use case для приема пакета, чтобы HTTP и MQTT не дублировали бизнес-логику.

## 10. Безопасность

Для MVP:

- каждый запрос от ESP32 должен содержать `X-Device-Key`;
- ключ устройства хранится в базе не в открытом виде, если хватает времени на реализацию;
- админские endpoints должны быть защищены JWT или временно закрыты хотя бы environment-флагом;
- Swagger разрешен только в `Development`.

Для следующего этапа:

- MQTT поверх TLS;
- ротация ключей устройств;
- ограничение частоты запросов;
- audit log команд.

## 11. Валидация телеметрии

Правила:

- `latitude` от `-90` до `90`;
- `longitude` от `-180` до `180`;
- `gpsSpeedKmh` не меньше `0`;
- `satellites` не меньше `0`;
- `hdop` не меньше `0`;
- `batteryVoltage` не меньше `0`;
- `deviceTimestampUtc` не должен быть сильно в будущем, допустимое отклонение - 5 минут;
- пакет без координат допустим, если `gpsFix = false`.

## 12. Online/offline логика

Устройство считается online, если последний heartbeat или telemetry packet был получен не позднее чем `OnlineTimeoutSeconds`.

Рекомендуемое значение:

```json
{
  "Telematics": {
    "OnlineTimeoutSeconds": 90,
    "DefaultTelemetryIntervalSeconds": 10
  }
}
```

Offline статус можно пересчитывать:

- при запросе состояния;
- фоновым worker раз в 30 секунд;
- через scheduled job.

Для MVP достаточно вычислять online при чтении состояния.

## 13. Интеграция с существующими сервисами

### CarService

`CarService` уже хранит `TelematicsDeviceId` и location snapshot. Интеграция должна идти через событие `TelemetryReceived`.

Поток:

1. ESP32 отправляет телеметрию в `TelematicsService`.
2. `TelematicsService` сохраняет пакет.
3. `TelematicsService` публикует `TelemetryReceived`.
4. `CarService` принимает событие и обновляет текущую позицию автомобиля.

### TripService

На следующем этапе `TripService` может слушать `TelemetryReceived` и писать track points активной поездки.

### Fine/ViolationService

На следующем этапе сервис штрафов слушает `DangerousDrivingDetected` и создает нарушение по правилам.

## 14. Docker и конфигурация

Добавить в `docker-compose.yml`:

- контейнер `telematics-service`;
- отдельную схему или базу PostgreSQL для телематики;
- RabbitMQ, если он еще не подключен;
- на MQTT этапе - broker, например Eclipse Mosquitto.

Пример переменных окружения:

```env
ConnectionStrings__TelematicsDb=Host=postgres;Port=5432;Database=carsharing_telematics;Username=postgres;Password=postgres
RabbitMq__Host=rabbitmq
RabbitMq__User=guest
RabbitMq__Password=guest
Telematics__OnlineTimeoutSeconds=90
Telematics__DefaultTelemetryIntervalSeconds=10
```

## 15. Тестирование микроконтроллера

### 15.1. Тест без ESP32

Проверить прием пакета через curl/Postman:

```bash
curl -X POST http://localhost:5007/api/telematics/ingest/http \
  -H "Content-Type: application/json" \
  -H "X-Device-Key: esp32-test-001" \
  -d "{\"latitude\":53.9023,\"longitude\":27.5619,\"gpsSpeedKmh\":15.5,\"gpsFix\":true,\"satellites\":7}"
```

Ожидаемый результат:

- API возвращает `202 Accepted`;
- запись появилась в таблице `TelemetryPackets`;
- `DeviceState` обновлен;
- в логах есть запись о принятом пакете.

### 15.2. Тест с ESP32

ESP32 должен:

1. Подключиться к Wi-Fi или GSM/GPRS.
2. Получить GPS fix от NEO-6M.
3. Сформировать JSON telemetry packet.
4. Отправить HTTP POST на `/api/telematics/ingest/http`.
5. Получить `202 Accepted`.
6. Отправлять heartbeat.
7. Забрать pending commands.
8. Подтвердить выполнение команды.

### 15.3. Минимальный сценарий защиты

Для демонстрации достаточно показать:

1. Устройство зарегистрировано в базе.
2. ESP32 отправляет координаты.
3. Backend показывает последнее состояние.
4. История пакетов доступна через API.
5. Команда `SetTelemetryInterval` создана на backend и получена ESP32.

## 16. Критерии приемки

MVP считается готовым, если:

- сервис запускается локально и в Docker;
- есть Swagger со всеми MVP endpoints;
- можно зарегистрировать устройство;
- можно привязать устройство к `carId`;
- можно принять валидный telemetry packet;
- невалидные координаты отклоняются;
- последний state устройства обновляется;
- heartbeat обновляет `LastSeenAtUtc`;
- можно получить историю пакетов;
- можно создать, получить и подтвердить команду;
- после приема телеметрии публикуется `TelemetryReceived` или хотя бы есть временная заглушка publisher с логом;
- добавлены миграции EF Core;
- есть README с инструкцией запуска и тестовым JSON для ESP32.

## 17. Что не входит в MVP

- полноценный MQTT over TLS;
- CAN-шина и расшифровка CAN frames;
- IMU-анализ резких маневров;
- расчет штрафов;
- расчет стоимости поездки;
- сложная геоаналитика;
- хранение трека поездки в оптимизированном time-series хранилище;
- production-grade device certificate management.

## 18. Рекомендуемый порядок реализации

1. Очистить шаблонный `WeatherForecast` код.
2. Добавить доменные сущности `TelematicsDevice`, `TelemetryPacket`, `DeviceState`, `DeviceCommand`.
3. Добавить DbContext и EF Core конфигурации.
4. Добавить регистрацию устройства и привязку к автомобилю.
5. Добавить прием HTTP telemetry.
6. Добавить `DeviceState`.
7. Добавить heartbeat.
8. Добавить commands API.
9. Добавить RabbitMQ publisher или временную abstraction-заглушку.
10. Добавить docker-compose настройки.
11. Проверить прием пакетов через Postman/curl.
12. Подключить ESP32.
13. После стабильного HTTP теста добавить MQTT.

