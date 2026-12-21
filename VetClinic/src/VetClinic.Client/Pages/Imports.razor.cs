using System.Text.Json;

namespace VetClinic.Client.Pages;

/// <summary>
/// Страница последних записей на приём, сохранённых через gRPC
/// </summary>
public partial class Imports : IAsyncDisposable
{
    private const int RefreshSeconds = 5;

    private readonly CancellationTokenSource _lifetime = new();
    private Task _refreshTask = Task.CompletedTask;
    private AppointmentRow[] _imports = [];
    private DateTime? _lastUpdatedAt;
    private bool _loading = true;
    private string? _error;

    /// <summary>
    /// Запускает обновление списка импортированных приёмов
    /// </summary>
    protected override void OnInitialized() => _refreshTask = RefreshAsync(_lifetime.Token);

    /// <summary>
    /// Останавливает обновление после ухода со страницы
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        await _lifetime.CancelAsync();
        await _refreshTask;
        _lifetime.Dispose();
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(RefreshSeconds));
        try
        {
            do
            {
                await LoadAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                await InvokeAsync(StateHasChanged);
            }
            while (await timer.WaitForNextTickAsync(cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            _imports = await Api.GetRecentImportsAsync(cancellationToken);
            _lastUpdatedAt = DateTime.Now;
            _error = null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _error = "Не удалось загрузить импортированные приёмы. Список обновится автоматически.";
        }
        finally
        {
            _loading = false;
        }
    }
}
