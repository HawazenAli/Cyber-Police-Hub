using System.Linq.Expressions;
using CPH.Data;
using CPH.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CPH.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly CphDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(CphDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _dbSet.ToListAsync();

    public async Task<T?> GetByIdAsync(object id)
        => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).ToListAsync();

    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Delete(T entity)
        => _dbSet.Remove(entity);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}

