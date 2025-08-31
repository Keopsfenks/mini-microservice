using System.Linq.Expressions;
using Logger.Application.Repositories;
using Logger.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Logger.Infrastructure.Repositories;

public class LoggerRepository<TEntity> : ILoggerRepository<TEntity> where TEntity : class {
    private readonly LoggerDbContext _context;
    private readonly DbSet<TEntity>  _dbSet;

    public LoggerRepository(LoggerDbContext context) {
        _context = context;
        _dbSet   = context.Set<TEntity>();
    }

    public IQueryable<TEntity> GetAll()             => _dbSet.AsNoTracking();
    public IQueryable<TEntity> GetAllWithTracking() => _dbSet.AsTracking();

    public IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> expression) =>
        _dbSet.Where(expression).AsNoTracking();

    public IQueryable<TEntity> WhereWithTracking(Expression<Func<TEntity, bool>> expression) =>
        _dbSet.Where(expression).AsTracking();

    public TEntity First(Expression<Func<TEntity, bool>> expression, bool isTrackingActive = true) =>
        isTrackingActive ? _dbSet.First(expression) : _dbSet.AsNoTracking().First(expression);

    public TEntity FirstOrDefault(Expression<Func<TEntity, bool>> expression, bool isTrackingActive = true) =>
        isTrackingActive ? _dbSet.FirstOrDefault(expression) : _dbSet.AsNoTracking().FirstOrDefault(expression);

    public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression,
                                                   CancellationToken               cancellationToken = default,
                                                   bool                            isTrackingActive  = true
    ) {
        return isTrackingActive
                   ? await _dbSet.FirstOrDefaultAsync(expression, cancellationToken)
                   : await _dbSet.AsNoTracking().FirstOrDefaultAsync(expression, cancellationToken);
    }

    public async Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> expression,
                                          CancellationToken               cancellationToken = default,
                                          bool                            isTrackingActive  = true
    ) {
        return isTrackingActive
                   ? await _dbSet.FirstAsync(expression, cancellationToken)
                   : await _dbSet.AsNoTracking().FirstAsync(expression, cancellationToken);
    }

    public async Task<TEntity> GetByExpressionAsync(Expression<Func<TEntity, bool>> expression,
                                                    CancellationToken               cancellationToken = default
    ) {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(expression, cancellationToken);
    }

    public async Task<TEntity> GetByExpressionWithTrackingAsync(Expression<Func<TEntity, bool>> expression,
                                                                CancellationToken cancellationToken = default
    ) {
        return await _dbSet.FirstOrDefaultAsync(expression, cancellationToken);
    }

    public async Task<TEntity> GetFirstAsync(CancellationToken cancellationToken = default) {
        return await _dbSet.AsNoTracking().FirstAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression,
                                     CancellationToken               cancellationToken = default
    ) {
        return await _dbSet.AnyAsync(expression, cancellationToken);
    }

    public bool Any(Expression<Func<TEntity, bool>> expression) => _dbSet.Any(expression);

    public TEntity GetByExpression(Expression<Func<TEntity, bool>> expression) =>
        _dbSet.AsNoTracking().FirstOrDefault(expression);

    public TEntity GetByExpressionWithTracking(Expression<Func<TEntity, bool>> expression) =>
        _dbSet.FirstOrDefault(expression);

    public TEntity GetFirst() => _dbSet.AsNoTracking().First();

    public async Task<EntityEntry<TEntity>> AddAsync(TEntity entity, CancellationToken cancellationToken = default) {
        var entry = await _dbSet.AddAsync(entity, cancellationToken);
        return entry;
    }

    public EntityEntry<TEntity> Add(TEntity entity) => _dbSet.Add(entity);

    public async Task AddRangeAsync(ICollection<TEntity> entities, CancellationToken cancellationToken = default) {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    public void                 AddRange(ICollection<TEntity> entities) => _dbSet.AddRange(entities);
    public EntityEntry<TEntity> Update(TEntity                entity)   => _dbSet.Update(entity);

    public EntityEntry<TEntity> SoftDelete(TEntity entity) {
        if (entity is Logger.Domain.Abstractions.Entity baseEntity) {
            baseEntity.IsDeleted = true;
            baseEntity.DeleteAt  = DateTimeOffset.UtcNow;
            return _dbSet.Update(entity);
        }

        return _dbSet.Update(entity);
    }

    public void UpdateRange(ICollection<TEntity> entities) => _dbSet.UpdateRange(entities);

    public async Task<EntityEntry<TEntity>> DeleteByIdAsync(string id) {
        var entity = await _dbSet.FindAsync(id);
        if (entity != null) {
            return _dbSet.Remove(entity);
        }

        return null;
    }

    public async Task<EntityEntry<TEntity>> DeleteByExpressionAsync(Expression<Func<TEntity, bool>> expression,
                                                                    CancellationToken cancellationToken = default
    ) {
        var entity = await _dbSet.FirstOrDefaultAsync(expression, cancellationToken);
        if (entity != null) {
            return _dbSet.Remove(entity);
        }

        return null;
    }

    public EntityEntry<TEntity> Delete(TEntity                   entity)   => _dbSet.Remove(entity);
    public void                 DeleteRange(ICollection<TEntity> entities) => _dbSet.RemoveRange(entities);

    public IQueryable<KeyValuePair<bool, int>> CountBy(Expression<Func<TEntity, bool>> expression,
                                                       CancellationToken               cancellationToken = default
    ) {
        var count = _dbSet.Count(expression);
        return new[] { new KeyValuePair<bool, int>(true, count) }.AsQueryable();
    }
}