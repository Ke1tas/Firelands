using System.Net.Http.Json;

namespace VetClinic.Client;

/// <summary>
/// Клиент для работы с Web API ветеринарной клиники
/// </summary>
/// <param name="http">Клиент для отправки HTTP-запросов</param>
public sealed class VetClinicApi(HttpClient http)
{
    /// <summary>
    /// Загружает записи на приём
    /// </summary>
    /// <returns>Список приёмов</returns>
    public async Task<AppointmentRow[]> GetAppointmentsAsync() =>
        await http.GetFromJsonAsync<AppointmentRow[]>("api/Appointments") ?? [];

    /// <summary>
    /// Загружает справочник питомцев
    /// </summary>
    /// <returns>Список питомцев</returns>
    public async Task<PetSummary[]> GetPetsAsync() =>
        await http.GetFromJsonAsync<PetSummary[]>("api/Pets") ?? [];

    /// <summary>
    /// Загружает справочник ветеринаров
    /// </summary>
    /// <returns>Список ветеринаров</returns>
    public async Task<VeterinarianSummary[]> GetVeterinariansAsync() =>
        await http.GetFromJsonAsync<VeterinarianSummary[]>("api/Veterinarians") ?? [];

    /// <summary>
    /// Создаёт или обновляет запись на приём
    /// </summary>
    /// <param name="form">Данные формы приёма</param>
    /// <param name="id">Идентификатор приёма или пустое значение при создании</param>
    public async Task SaveAppointmentAsync(AppointmentForm form, int? id)
    {
        using var response = id is int appointmentId
            ? await http.PutAsJsonAsync($"api/Appointments/{appointmentId}", form)
            : await http.PostAsJsonAsync("api/Appointments", form);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Удаляет запись на приём
    /// </summary>
    /// <param name="id">Идентификатор приёма</param>
    public async Task DeleteAppointmentAsync(int id)
    {
        using var response = await http.DeleteAsync($"api/Appointments/{id}");
        response.EnsureSuccessStatusCode();
    }
}
