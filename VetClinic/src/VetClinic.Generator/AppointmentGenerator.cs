using Bogus;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Extensions.Options;
using VetClinic.Contracts;

namespace VetClinic.Generator;

/// <summary>
/// Фоновый сервис, который генерирует записи на приём и отправляет их по gRPC
/// </summary>
/// <param name="client">Клиент для получения идентификаторов и отправки приёмов</param>
/// <param name="settings">Настройки размера пакета и интервала генерации</param>
/// <param name="logger">Журнал результатов отправки и ошибок связи</param>
public sealed class AppointmentGenerator(
    AppointmentImport.AppointmentImportClient client,
    IOptions<GenerationOptions> settings,
    ILogger<AppointmentGenerator> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.Value.IntervalSeconds));
        AppointmentContract[]? pendingBatch = null;

        do
        {
            try
            {
                pendingBatch ??= await GenerateBatchAsync(stoppingToken);
                if (pendingBatch.Length > 0)
                {
                    var result = await SendBatchAsync(pendingBatch, stoppingToken);
                    logger.LogInformation("Приёмы переданы по gRPC. Сохранено {InsertedCount}, повторов {DuplicateCount}",
                        result.InsertedCount, result.DuplicateCount);
                }

                pendingBatch = null;
            }
            catch (RpcException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (RpcException ex) when (ex.StatusCode is StatusCode.Unavailable or StatusCode.DeadlineExceeded or StatusCode.Aborted)
            {
                logger.LogWarning("Временная ошибка gRPC {StatusCode}. Попытка повторится в следующем цикле", ex.StatusCode);
            }
            catch (RpcException ex)
            {
                logger.LogWarning("Сервер отклонил пакет. Код gRPC {StatusCode}, причина {Detail}", ex.StatusCode, ex.Status.Detail);
                pendingBatch = null;
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task<AppointmentContract[]> GenerateBatchAsync(CancellationToken cancellationToken)
    {
        var references = await client.GetReferencesAsync(new Empty(),
            deadline: DateTime.UtcNow.AddSeconds(15), cancellationToken: cancellationToken);

        if (references.PetIds.Count == 0 || references.VeterinarianIds.Count == 0)
        {
            logger.LogInformation("Для генерации записей нужны питомцы и ветеринары");
            return [];
        }

        var now = DateTime.UtcNow;
        var faker = new Faker<AppointmentContract>()
            .RuleFor(a => a.SourceId, _ => Guid.NewGuid().ToString("D"))
            .RuleFor(a => a.StartsAt, f => Timestamp.FromDateTime(now.AddMinutes(f.Random.Int(1, 30 * 24 * 60))))
            .RuleFor(a => a.RoomNumber, f => f.Random.Int(101, 105))
            .RuleFor(a => a.IsFollowUp, f => f.Random.Bool())
            .RuleFor(a => a.PetId, f => f.PickRandom<int>(references.PetIds))
            .RuleFor(a => a.VeterinarianId, f => f.PickRandom<int>(references.VeterinarianIds));

        return [.. faker.Generate(settings.Value.BatchSize)];
    }

    private async Task<ImportResult> SendBatchAsync(IEnumerable<AppointmentContract> appointments, CancellationToken cancellationToken)
    {
        using var call = client.Import(deadline: DateTime.UtcNow.AddSeconds(15), cancellationToken: cancellationToken);

        foreach (var appointment in appointments)
        {
            await call.RequestStream.WriteAsync(appointment, cancellationToken);
        }

        await call.RequestStream.CompleteAsync();
        return await call.ResponseAsync;
    }
}
