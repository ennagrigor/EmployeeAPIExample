using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Repositories;

public class EmployeeRepository(AppDbContext db) : EfRepository<Employee>(db), IEmployeeRepository
{
    private readonly AppDbContext _db = db;

    public Task<Employee?> GetByEmailAsync(string email) =>
        _db.Employees.FirstOrDefaultAsync(e => e.Email == email);
}
