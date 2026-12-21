using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.SqlServer.Repositories;

/// <summary>
/// Репозиторий импорта записей на приём в SQL Server
/// </summary>
/// <param name="db">Контекст базы данных ветеринарной клиники</param>
public sealed class AppointmentImportRepository(VetClinicDbContext db) : IAppointmentImportRepository
{
    /// <inheritdoc />
    public Task<Appointment[]> GetRecentImportsAsync(int limit, CancellationToken cancellationToken) =>
        db.Appointments.AsNoTracking()
            .Where(appointment => appointment.ImportId.HasValue)
            .OrderByDescending(appointment => appointment.Id)
            .Take(limit)
            .Include(appointment => appointment.Pet)
            .Include(appointment => appointment.Veterinarian)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public Task<int[]> GetPetIdsAsync(CancellationToken cancellationToken) =>
        db.Pets.Select(pet => pet.Id).ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public Task<int[]> GetVeterinarianIdsAsync(CancellationToken cancellationToken) =>
        db.Veterinarians.Select(vet => vet.Id).ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Guid[]> GetExistingImportIdsAsync(Guid[] importIds, CancellationToken cancellationToken) =>
        db.Appointments
            .Where(appointment => appointment.ImportId.HasValue && importIds.Contains(appointment.ImportId.Value))
            .Select(appointment => appointment.ImportId!.Value)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task AddRangeAsync(IReadOnlyCollection<Appointment> appointments, CancellationToken cancellationToken)
    {
        db.Appointments.AddRange(appointments);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException
            { Number: SqlServerErrorNumbers.ConstraintViolation })
        {
            throw new AppointmentReferencesNotFoundException(ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException
            { Number: SqlServerErrorNumbers.UniqueIndexViolation or SqlServerErrorNumbers.UniqueConstraintViolation })
        {
            throw new DuplicateEntityException(ex);
        }
    }
}
