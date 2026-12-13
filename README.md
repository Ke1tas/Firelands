# Разработка корпоративных приложений

## Лабораторная работа №4 — Инфраструктура

Вариант 44 — ветеринарная клиника, MS SQL Server, gRPC.

`VetClinic.Generator` создаёт записи на приём через Bogus. Его единственный проектный референс — библиотека `VetClinic.Contracts` с gRPC-контрактом.

По умолчанию генератор отправляет по 5 записей через клиентский поток gRPC сразу после запуска и затем каждые 15 секунд. Web API сохраняет пакет в SQL Server и пропускает повторы.

### Запуск и проверка

1. Запустите Docker Desktop. Для локального HTTPS выполните `dotnet dev-certs https --trust`, если сертификат ещё не был настроен.
2. Из корня репозитория запустите `dotnet run --project VetClinic/src/VetClinic.AppHost`. Aspire запустит SQL Server, Web API и генератор. Генератор начнёт работу после успешной проверки `/health` у API.
3. В панели Aspire откройте логи ресурса `generator` и найдите запись «Приёмы переданы по gRPC» с числом сохранённых записей.
4. Откройте [Swagger](http://localhost:5163/swagger) и выполните `GET /api/Appointments`. Повторите запрос после следующего цикла генерации, чтобы увидеть новые приёмы.

Размер пакета и интервал можно изменить в `VetClinic/src/VetClinic.Generator/appsettings.json` в разделе `Generation`. Для отдельного запуска генератора укажите адрес HTTPS Web API через `Grpc__Endpoint`. При запуске через Aspire адрес передаёт AppHost.

## Лабораторная работа №3 — ORM

Web API хранит данные в SQL Server через EF Core. Проект `VetClinic.Infrastructure.SqlServer` содержит контекст, репозиторий и миграции. `InitialCreate` создаёт шесть таблиц и внешние ключи, `SeedClinicData` загружает 62 демонстрационные записи из лабораторной №2, а `AddClinicFieldConstraints` ограничивает длину строк и добавляет уникальный индекс для номера паспорта врача. При запуске API применяет ожидающие миграции до обработки запросов.

API возвращает HTTP 409 при повторном номере паспорта врача и при удалении записи, на которую ссылаются другие записи.

### Запуск

Понадобятся .NET SDK 10 и запущенный Docker с поддержкой Linux-контейнеров. На Windows запустите [Docker Desktop](https://docs.docker.com/desktop/setup/install/windows-install/). Проверьте командой `docker info --format '{{.OSType}}'`, что Docker отвечает и выводит `linux`. Из корня репозитория выполните:

```powershell
dotnet dev-certs https --trust
dotnet run --project VetClinic/src/VetClinic.AppHost
```

В панели будут видны ресурсы `sqlserver`, `vetclinic` и `webapi`. При первом запуске Docker скачает образ SQL Server, поэтому запуск может занять несколько минут.
После запуска `webapi` откройте [Swagger](http://localhost:5163/swagger). Проверить доступность API и подключение к базе можно по адресу [http://localhost:5163/health](http://localhost:5163/health).

Если команда `docker` распознаётся, но не может подключиться к движку, запустите Docker Desktop и дождитесь его готовности. Затем перезапустите AppHost.

### Проверка

1. Выполните `GET /api/Breeds`. На чистой базе в ответе будет 12 пород.
2. Выполните `GET /api/Owners/multiple-pets`. В ответе будут Иванов и Петров, у каждого по два питомца.
3. Создайте породу через `POST /api/Breeds`, например с телом `{"name":"Такса","species":2}`. Запомните ID из ответа `201 Created`.
4. Остановите AppHost через Ctrl+C. Дождитесь остановки контейнера SQL Server в Docker Desktop и снова запустите AppHost. `GET /api/Breeds/{id}` должен вернуть созданную породу. SQL Server хранит данные в Docker-томе между запусками.

### Результат запуска

![SQL Server, база vetclinic и Web API запущены через Aspire](docs/lab3-sqlserver-aspire.png)

---
