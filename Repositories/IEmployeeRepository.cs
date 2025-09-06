using EmployeeApi.Models;

namespace EmployeeApi.Repositories;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByEmailAsync(string email);
}
