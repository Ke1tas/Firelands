using System.Net;
using System.Text.Json;

namespace VetClinic.Client.Pages;

/// <summary>
/// Страница расписания и управления записями на приём
/// </summary>
public partial class Appointments
{
    private AppointmentRow[] _appointments = [];
    private PetSummary[] _pets = [];
    private VeterinarianSummary[] _veterinarians = [];
    private AppointmentForm? _editor;
    private AppointmentRow? _pendingDelete;
    private int? _editingId;
    private bool _loading = true;
    private bool _busy;
    private string? _loadError;
    private string? _actionError;
    private string? _notice;
    private string _search = string.Empty;
    private string _visitType = string.Empty;

    private IEnumerable<AppointmentRow> VisibleAppointments
    {
        get
        {
            var query = _search.Trim();
            return _appointments
                .Where(a => string.IsNullOrEmpty(_visitType) || a.IsFollowUp == (_visitType == "follow-up"))
                .Where(a => query.Length == 0
                    || a.PetName?.Contains(query, StringComparison.OrdinalIgnoreCase) == true
                    || a.VeterinarianName?.Contains(query, StringComparison.OrdinalIgnoreCase) == true
                    || a.RoomNumber.ToString().Contains(query, StringComparison.Ordinal))
                .OrderByDescending(a => a.DateTime)
                .ThenByDescending(a => a.Id);
        }
    }

    /// <summary>
    /// Загружает расписание и справочники при открытии страницы
    /// </summary>
    protected override Task OnInitializedAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        _loading = true;
        _loadError = null;
        try
        {
            var appointmentsTask = Api.GetAppointmentsAsync();
            var petsTask = Api.GetPetsAsync();
            var vetsTask = Api.GetVeterinariansAsync();
            await Task.WhenAll(appointmentsTask, petsTask, vetsTask);

            _appointments = await appointmentsTask;
            _pets = await petsTask;
            _veterinarians = await vetsTask;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _loadError = "Не удалось загрузить данные клиники. Проверьте запуск Web API и нажмите «Обновить».";
        }
        finally
        {
            _loading = false;
        }
    }

    private void StartCreate()
    {
        CancelAction();
        _notice = null;
        _editor = new AppointmentForm
        {
            DateTime = DateTime.SpecifyKind(DateTime.Now.AddHours(1), DateTimeKind.Unspecified),
            RoomNumber = 101
        };
    }

    private void StartEdit(AppointmentRow appointment)
    {
        CancelAction();
        _notice = null;
        _editingId = appointment.Id;
        _editor = new AppointmentForm
        {
            DateTime = appointment.DateTime,
            RoomNumber = appointment.RoomNumber,
            IsFollowUp = appointment.IsFollowUp,
            PetId = appointment.PetId,
            VeterinarianId = appointment.VeterinarianId
        };
    }

    private void ConfirmDelete(AppointmentRow appointment)
    {
        CancelAction();
        _notice = null;
        _pendingDelete = appointment;
    }

    private void CancelAction()
    {
        _editor = null;
        _pendingDelete = null;
        _editingId = null;
        _actionError = null;
    }

    private async Task SaveAsync()
    {
        if (_editor is null || _busy) return;

        _busy = true;
        _actionError = null;
        try
        {
            await Api.SaveAppointmentAsync(_editor, _editingId);
            _notice = _editingId is null ? "Приём добавлен." : "Приём обновлён.";
            CancelAction();
            await LoadAsync();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            _actionError = "Проверьте данные приёма и актуальность выбранного питомца и ветеринара.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _actionError = "Не удалось подтвердить сохранение. Обновите список перед повторной попыткой.";
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (_pendingDelete is null || _busy) return;

        _busy = true;
        _actionError = null;
        try
        {
            await Api.DeleteAppointmentAsync(_pendingDelete.Id);
            _notice = "Приём удалён.";
            CancelAction();
            await LoadAsync();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _actionError = "Не удалось подтвердить удаление. Обновите список перед повторной попыткой.";
        }
        finally
        {
            _busy = false;
        }
    }
}
