using System.Globalization;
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
    public Task<AppointmentRow[]> GetAppointmentsAsync() =>
        GetListAsync<AppointmentRow>("api/Appointments");

    /// <summary>
    /// Загружает последние приёмы, сохранённые через gRPC
    /// </summary>
    /// <param name="cancellationToken">Токен отмены запроса</param>
    public Task<AppointmentRow[]> GetRecentImportsAsync(CancellationToken cancellationToken) =>
        GetListAsync<AppointmentRow>("api/Appointments/imported", cancellationToken);

    /// <summary>
    /// Загружает справочник питомцев
    /// </summary>
    /// <returns>Список питомцев</returns>
    public Task<PetSummary[]> GetPetsAsync() =>
        GetListAsync<PetSummary>("api/Pets");

    /// <summary>
    /// Загружает справочник ветеринаров
    /// </summary>
    /// <returns>Список ветеринаров</returns>
    public Task<VeterinarianSummary[]> GetVeterinariansAsync() =>
        GetListAsync<VeterinarianSummary>("api/Veterinarians");

    /// <summary>
    /// Загружает справочник пород
    /// </summary>
    public Task<BreedSummary[]> GetBreedsAsync() =>
        GetListAsync<BreedSummary>("api/Breeds");

    /// <summary>
    /// Загружает ветеринаров с нужной специализацией
    /// </summary>
    /// <param name="species">Код вида животного</param>
    public Task<VeterinarianSummary[]> GetVeterinariansBySpeciesAsync(int species) =>
        GetListAsync<VeterinarianSummary>($"api/Veterinarians/by-species?species={species}");

    /// <summary>
    /// Загружает питомцев, записанных к выбранному ветеринару
    /// </summary>
    /// <param name="veterinarianId">Идентификатор ветеринара</param>
    public Task<PetSummary[]> GetPetsByDoctorAsync(int veterinarianId) =>
        GetListAsync<PetSummary>($"api/Pets/by-doctor/{veterinarianId}");

    /// <summary>
    /// Загружает количество повторных приёмов для выбранной породы
    /// </summary>
    /// <param name="breedId">Идентификатор породы</param>
    public Task<int> GetFollowUpCountAsync(int breedId) =>
        http.GetFromJsonAsync<int>($"api/Appointments/follow-up-count?breedId={breedId}");

    /// <summary>
    /// Загружает владельцев, у которых есть несколько питомцев
    /// </summary>
    public Task<OwnerSummary[]> GetOwnersWithMultiplePetsAsync() =>
        GetListAsync<OwnerSummary>("api/Owners/multiple-pets");

    /// <summary>
    /// Загружает приёмы за выбранный месяц в указанном кабинете
    /// </summary>
    /// <param name="roomNumber">Номер кабинета</param>
    /// <param name="month">Дата в выбранном месяце</param>
    public Task<AppointmentRow[]> GetAppointmentsByRoomAsync(int roomNumber, DateTime month)
    {
        var date = month.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return GetListAsync<AppointmentRow>($"api/Appointments/by-room?roomNumber={roomNumber}&date={date}");
    }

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

    private async Task<T[]> GetListAsync<T>(string route, CancellationToken cancellationToken = default) =>
        await http.GetFromJsonAsync<T[]>(route, cancellationToken) ?? [];
}
