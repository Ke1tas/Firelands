using System.Net;
using System.Text.Json;

namespace VetClinic.Client.Pages;

/// <summary>
/// Страница расписания и управления записями на приём
/// </summary>
public partial class Appointments
{
    private AppointmentRow[] appointments = [];
    private PetSummary[] pets = [];
    private VeterinarianSummary[] veterinarians = [];
    private AppointmentForm? editor;
    private AppointmentRow? pendingDelete;
    private int? editingId;
    private bool loading = true;
    private bool busy;
    private string? loadError;
    private string? actionError;
    private string? notice;
    private string search = string.Empty;
    private string visitType = string.Empty;

    private IEnumerable<AppointmentRow> VisibleAppointments
    {
        get
        {
            var query = search.Trim();
            return appointments
                .Where(a => string.IsNullOrEmpty(visitType) || a.IsFollowUp == (visitType == "follow-up"))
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
        loading = true;
        loadError = null;
        try
        {
            var appointmentsTask = Api.GetAppointmentsAsync();
            var petsTask = Api.GetPetsAsync();
            var vetsTask = Api.GetVeterinariansAsync();
            await Task.WhenAll(appointmentsTask, petsTask, vetsTask);

            appointments = await appointmentsTask;
            pets = await petsTask;
            veterinarians = await vetsTask;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            loadError = "Не удалось загрузить данные клиники. Проверьте запуск Web API и нажмите «Обновить».";
        }
        finally
        {
            loading = false;
        }
    }

    private void StartCreate()
    {
        CancelAction();
        notice = null;
        editor = new AppointmentForm
        {
            DateTime = DateTime.SpecifyKind(DateTime.Now.AddHours(1), DateTimeKind.Unspecified),
            RoomNumber = 101
        };
    }

    private void StartEdit(AppointmentRow appointment)
    {
        CancelAction();
        notice = null;
        editingId = appointment.Id;
        editor = new AppointmentForm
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
        notice = null;
        pendingDelete = appointment;
    }

    private void CancelAction()
    {
        editor = null;
        pendingDelete = null;
        editingId = null;
        actionError = null;
    }

    private async Task SaveAsync()
    {
        if (editor is null || busy) return;

        busy = true;
        actionError = null;
        try
        {
            await Api.SaveAppointmentAsync(editor, editingId);
            notice = editingId is null ? "Приём добавлен." : "Приём обновлён.";
            CancelAction();
            await LoadAsync();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            actionError = "Проверьте данные приёма и актуальность выбранного питомца и ветеринара.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            actionError = "Не удалось подтвердить сохранение. Обновите список перед повторной попыткой.";
        }
        finally
        {
            busy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (pendingDelete is null || busy) return;

        busy = true;
        actionError = null;
        try
        {
            await Api.DeleteAppointmentAsync(pendingDelete.Id);
            notice = "Приём удалён.";
            CancelAction();
            await LoadAsync();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            actionError = "Не удалось подтвердить удаление. Обновите список перед повторной попыткой.";
        }
        finally
        {
            busy = false;
        }
    }
}
