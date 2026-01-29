namespace Domain.Abstracts;

public interface IRepository<T> where T : Entity
{
    T? Get(Func<T, bool>? predicate = null);
    Task<IEnumerable<T>> GetAllAsync(
        Func<T, bool>? predicate = null, 
        CancellationToken cancellationToken = default);
    Task AddAsync(T entity);
}
