using EmployeeApi.Dtos;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(EmployeeDto dto);
    Task UpdateAsync(int id, EmployeeDto dto);
    Task DeleteAsync(int id);

    Task<int> ImportAsync(Stream fileStream, string contentTypeOrExt);
    Task<(string fileName, byte[] bytes)> ExportAsync(string format); // csv|json
}
