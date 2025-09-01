using Auth.Application.Repositories;
using Auth.Infrastructure.Context;

namespace Auth.Infrastructure.Repositories;

using System.Linq.Expressions;
using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

/// <summary>
/// Ortak repository işlemlerini sağlayan sınıf.
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public sealed class AuthRepository<TEntity> : IAuthRepository<TEntity> where TEntity : class {
    private DbSet<TEntity> Entity { get; init; }

    public AuthRepository(AuthDbContext context) {
        Entity = context.Set<TEntity>();
    }

    public EntityEntry<TEntity> Add(TEntity entity) {
        var result = Entity.Add(entity);

        return result;
    }

    public async Task<EntityEntry<TEntity>> AddAsync(TEntity entity, CancellationToken cancellationToken = default) {
        var result = await Entity.AddAsync(entity, cancellationToken);

        return result;
    }

    public async Task AddRangeAsync(ICollection<TEntity> entities, CancellationToken cancellationToken = default) {
        await Entity.AddRangeAsync(entities, cancellationToken);
    }

    public bool Any(Expression<Func<TEntity, bool>> expression) {
        return Entity.Any(expression);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression,
                                     CancellationToken               cancellationToken = default
    ) {
        return await Entity.AnyAsync(expression, cancellationToken);
    }

    public EntityEntry<TEntity> Delete(TEntity entity) {
        var result = Entity.Remove(entity);

        return result;
    }

    public async Task<EntityEntry<TEntity>> DeleteByExpressionAsync(Expression<Func<TEntity, bool>> expression,
                                                                    CancellationToken cancellationToken = default
    ) {
        TEntity entity = await Entity.Where(expression).AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        var     result = Entity.Remove(entity);

        return result;
    }

    public async Task<EntityEntry<TEntity>> DeleteByIdAsync(string id) {
        // This method requires Entity base class with string Id, so we'll throw for now
        // or implement a different approach if needed
        throw new NotImplementedException("DeleteByIdAsync is not supported for generic entities without Entity base class");
    }

    public void DeleteRange(ICollection<TEntity> entities) {
        Entity.RemoveRange(entities);
    }

    public IQueryable<TEntity> GetAll() {
        return Entity.AsNoTracking().AsQueryable();
    }

    public IQueryable<TEntity> GetAllWithTracking() {
        return Entity.AsQueryable();
    }

    public TEntity GetByExpression(Expression<Func<TEntity, bool>> expression) {
        TEntity entity = Entity.Where(expression).AsNoTracking().FirstOrDefault();
        return entity;
    }

    public async Task<TEntity> GetByExpressionAsync(Expression<Func<TEntity, bool>> expression,
                                                    CancellationToken               cancellationToken = default
    ) {
        TEntity entity = await Entity.Where(expression).AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return entity;
    }

    public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression,
                                                   CancellationToken               cancellationToken = default,
                                                   bool                            isTrackingActive  = true
    ) {
        TEntity entity;
        if (isTrackingActive) {
            entity = await Entity.Where(expression).FirstOrDefaultAsync(cancellationToken);
        }
        else {
            entity = await Entity.Where(expression).AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        }

        return entity;
    }




    public TEntity GetByExpressionWithTracking(Expression<Func<TEntity, bool>> expression) {
        TEntity entity = Entity.Where(expression).FirstOrDefault();
        return entity;
    }

    public async Task<TEntity> GetByExpressionWithTrackingAsync(Expression<Func<TEntity, bool>> expression,
                                                                CancellationToken cancellationToken = default
    ) {
        TEntity entity = await Entity.Where(expression).FirstOrDefaultAsync(cancellationToken);
        return entity;
    }

    public TEntity GetFirst() {
        TEntity entity = Entity.AsNoTracking().FirstOrDefault();
        return entity;
    }

    public async Task<TEntity> GetFirstAsync(CancellationToken cancellationToken = default) {
        TEntity entity = await Entity.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return entity;
    }

    public IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> expression) {
        return Entity.AsNoTracking().Where(expression).AsQueryable();
    }

    public IQueryable<TEntity> WhereWithTracking(Expression<Func<TEntity, bool>> expression) {
        return Entity.Where(expression).AsQueryable();
    }

    public EntityEntry<TEntity> Update(TEntity entity) {
        var result = Entity.Update(entity);

        return result;
    }

    public EntityEntry<TEntity> SoftDelete(TEntity entity) {
        // Check if entity has IsDeleted property
        var isDeletedProperty = entity.GetType().GetProperty("IsDeleted");
        if (isDeletedProperty != null) {
            isDeletedProperty.SetValue(entity, true);
        }

        var result = Entity.Update(entity);

        return result;
    }

    public void UpdateRange(ICollection<TEntity> entities) {
        Entity.UpdateRange(entities);
    }

    public void AddRange(ICollection<TEntity> entities) {
        Entity.AddRange(entities);
    }

    public TEntity FirstOrDefault(Expression<Func<TEntity, bool>> expression, bool isTrackingActive = true) {
        if (isTrackingActive) {
            return Entity.FirstOrDefault(expression);
        }

        return Entity.AsNoTracking().FirstOrDefault(expression);
    }

    public IQueryable<KeyValuePair<bool, int>> CountBy(Expression<Func<TEntity, bool>> expression,
                                                       CancellationToken               cancellationToken = default
    ) {
        // This method requires Entity base class, so we'll return empty for now
        // or implement a different approach if needed
        return Enumerable.Empty<KeyValuePair<bool, int>>().AsQueryable();
    }

    public TEntity First(Expression<Func<TEntity, bool>> expression, bool isTrackingActive = true) {
        if (isTrackingActive) {
            return Entity.First(expression);
        }

        return Entity.AsNoTracking().First(expression);
    }

    public async Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> expression,
                                          CancellationToken               cancellationToken = default,
                                          bool                            isTrackingActive  = true
    ) {
        if (isTrackingActive) {
            return await Entity.FirstAsync(expression, cancellationToken);
        }

        return await Entity.AsNoTracking().FirstAsync(expression, cancellationToken);
    }
}