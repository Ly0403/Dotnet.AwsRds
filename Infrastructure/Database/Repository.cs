using Domain.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public sealed class Repository<T>(
    WriteDbContext writeDbContext,
    ReadDbContext readDbContext) 
    : IRepository<T> where T : Entity
{
    public async Task AddAsync(T entity) =>
        await writeDbContext.Set<T>().AddAsync(entity);

    public T? Get(Func<T, bool>? predicate = null) =>
        predicate is null ? readDbContext.Set<T>().FirstOrDefault()
            : readDbContext.Set<T>().Where(predicate).FirstOrDefault();

    public async Task<IEnumerable<T>> GetAllAsync(Func<T, bool>? predicate = null, CancellationToken cancellationToken = default) =>
        predicate is null ? await readDbContext.Set<T>().ToListAsync(cancellationToken)
            : readDbContext.Set<T>().Where(predicate);
}
