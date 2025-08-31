using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Catalog.Application.Repositories;


/// <summary>
/// Genel repository arayüzü, temel CRUD işlemlerini tanımlar.
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public interface ICatalogRepository<TEntity> where TEntity : class {
    IQueryable<TEntity> GetAll();
    IQueryable<TEntity> GetAllWithTracking();
    IQueryable<TEntity> Where(Expression<Func<TEntity, bool>>             expression);
    IQueryable<TEntity> WhereWithTracking(Expression<Func<TEntity, bool>> expression);
    TEntity             First(Expression<Func<TEntity, bool>>             expression, bool isTrackingActive = true);
    TEntity             FirstOrDefault(Expression<Func<TEntity, bool>>    expression, bool isTrackingActive = true);

    Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression,
                                      CancellationToken               cancellationToken = default,
                                      bool                            isTrackingActive  = true
    );


    Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> expression,
                             CancellationToken               cancellationToken = default,
                             bool                            isTrackingActive  = true
    );

    Task<TEntity> GetByExpressionAsync(Expression<Func<TEntity, bool>> expression,
                                       CancellationToken               cancellationToken = default
    );

    Task<TEntity> GetByExpressionWithTrackingAsync(Expression<Func<TEntity, bool>> expression,
                                                   CancellationToken               cancellationToken = default
    );

    Task<TEntity> GetFirstAsync(CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default);
    bool Any(Expression<Func<TEntity, bool>> expression);
    TEntity GetByExpression(Expression<Func<TEntity, bool>> expression);
    TEntity GetByExpressionWithTracking(Expression<Func<TEntity, bool>> expression);
    TEntity GetFirst();
    Task<EntityEntry<TEntity>> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    EntityEntry<TEntity> Add(TEntity entity);
    Task AddRangeAsync(ICollection<TEntity> entities, CancellationToken cancellationToken = default);
    void AddRange(ICollection<TEntity> entities);
    EntityEntry<TEntity> Update(TEntity entity);

    EntityEntry<TEntity>       SoftDelete(TEntity               entity);
    void                       UpdateRange(ICollection<TEntity> entities);
    Task<EntityEntry<TEntity>> DeleteByIdAsync(string           id);

    Task<EntityEntry<TEntity>> DeleteByExpressionAsync(Expression<Func<TEntity, bool>> expression,
                                                       CancellationToken               cancellationToken = default
    );

    EntityEntry<TEntity> Delete(TEntity                   entity);
    void                 DeleteRange(ICollection<TEntity> entities);

    IQueryable<KeyValuePair<bool, int>> CountBy(Expression<Func<TEntity, bool>> expression,
                                                CancellationToken               cancellationToken = default
    );
}