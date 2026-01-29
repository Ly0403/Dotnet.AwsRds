using Domain.Abstracts;

namespace Infrastructure.Database;

public sealed class UnitOfWork(WriteDbContext writeDbContext) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => 
        await writeDbContext.SaveChangesAsync(cancellationToken);
}