using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Infrastructure.SqlServer.Repositories;

public sealed class EfRepository<T>(VetClinicDbContext context, IQueryable<T> query) : IRepository<T>
    where T : class, IEntity
{
    private const int ConstraintViolation = 547;
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;

    public async Task<IEnumerable<T>> GetAllAsync() =>
        await query.OrderBy(entity => entity.Id).ToListAsync();

    public Task<T?> GetByIdAsync(int id) =>
        query.FirstOrDefaultAsync(entity => entity.Id == id);

    public Task AddAsync(T entity)
    {
        context.Set<T>().Add(entity);
        return SaveChangesAsync();
    }

    public Task UpdateAsync(T entity)
    {
        context.Entry(entity).State = EntityState.Modified;
        return SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            return await context.Set<T>().Where(entity => entity.Id == id).ExecuteDeleteAsync() > 0;
        }
        catch (SqlException ex) when (ex.Number == ConstraintViolation)
        {
            throw new EntityInUseException(ex);
        }
    }

    private async Task SaveChangesAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException
            { Number: UniqueIndexViolation or UniqueConstraintViolation })
        {
            throw new DuplicateEntityException(ex);
        }
    }
}
