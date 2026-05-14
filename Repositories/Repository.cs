using System.Linq.Expressions;
using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly GelebeDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(GelebeDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
        => await _dbSet.FindAsync(id);

    public virtual async Task<List<T>> GetAllAsync()
        => await _dbSet.ToListAsync();

    public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).ToListAsync();

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public virtual void Update(T entity)
        => _dbSet.Update(entity);

    public virtual void Remove(T entity)
        => _dbSet.Remove(entity);

    public virtual async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
