using EmployeeApi.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EmployeeApi.Repositories;

public class EfRepository<T>(AppDbContext db) : IRepository<T> where T : class
{
    private readonly AppDbContext _db = db;

    public async Task<T?> GetByIdAsync(int id) => await _db.Set<T>().FindAsync(id);

    public async Task<List<T>> ListAsync(Expression<Func<T, bool>>? filter = null)
    {
        IQueryable<T> q = _db.Set<T>();
        if (filter != null) q = q.Where(filter);
        return await q.ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        _db.Set<T>().Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _db.Set<T>().Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _db.Set<T>().Remove(entity);
        await _db.SaveChangesAsync();
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}