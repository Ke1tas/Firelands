using System.Text.Json;

namespace VetClinic.Client.Pages;

/// <summary>
/// Страница аналитических запросов ветеринарной клиники
/// </summary>
public partial class Analytics
{
    private enum Report
    {
        VeterinariansBySpecies,
        PetsByDoctor,
        FollowUpsByBreed,
        OwnersWithMultiplePets,
        AppointmentsByRoom
    }

    private Report _report;
    private int _species = 1;
    private int _veterinarianId;
    private int _breedId;
    private int _roomNumber = 101;
    private DateTime _month = DateTime.Today;
    private VeterinarianSummary[] _veterinarians = [];
    private BreedSummary[] _breeds = [];
    private string[]? _rows;
    private bool _loadingLookups;
    private bool _running;
    private string? _lookupError;
    private string? _queryError;

    private bool CanRunReport => _report switch
    {
        Report.PetsByDoctor => _veterinarianId > 0,
        Report.FollowUpsByBreed => _breedId > 0,
        Report.AppointmentsByRoom => _roomNumber is >= 1 and <= 1000,
        _ => true
    };

    /// <summary>
    /// Загружает справочники для выбора параметров аналитики
    /// </summary>
    protected override Task OnInitializedAsync() => LoadLookupsAsync();

    private async Task LoadLookupsAsync()
    {
        _loadingLookups = true;
        _lookupError = null;
        try
        {
            var veterinarians = Api.GetVeterinariansAsync();
            var breeds = Api.GetBreedsAsync();
            await Task.WhenAll(veterinarians, breeds);
            _veterinarians = (await veterinarians).OrderBy(veterinarian => veterinarian.FullName).ToArray();
            _breeds = (await breeds).OrderBy(breed => breed.Name).ToArray();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _lookupError = "Не удалось загрузить список пород и ветеринаров.";
        }
        finally
        {
            _loadingLookups = false;
        }
    }

    private void ClearResult()
    {
        _rows = null;
        _queryError = null;
    }

    private async Task RunReportAsync()
    {
        if (_running || !CanRunReport)
        {
            return;
        }

        _running = true;
        ClearResult();
        try
        {
            _rows = _report switch
            {
                Report.VeterinariansBySpecies => (await Api.GetVeterinariansBySpeciesAsync(_species))
                    .Select(veterinarian => veterinarian.FullName).ToArray(),
                Report.PetsByDoctor => (await Api.GetPetsByDoctorAsync(_veterinarianId))
                    .Select(pet => pet.Name).ToArray(),
                Report.FollowUpsByBreed => [$"Повторных приёмов — {await Api.GetFollowUpCountAsync(_breedId)}"],
                Report.OwnersWithMultiplePets => (await Api.GetOwnersWithMultiplePetsAsync())
                    .Select(owner => $"{owner.FullName} · питомцев {owner.PetsCount}").ToArray(),
                Report.AppointmentsByRoom => (await Api.GetAppointmentsByRoomAsync(_roomNumber, _month))
                    .Select(appointment => $"{appointment.DateTime:dd.MM.yyyy HH:mm} · {appointment.PetName} · {appointment.VeterinarianName}")
                    .ToArray(),
                _ => throw new InvalidOperationException("Неизвестный аналитический запрос")
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _queryError = "Не удалось выполнить запрос. Попробуйте ещё раз.";
        }
        finally
        {
            _running = false;
        }
    }
}
