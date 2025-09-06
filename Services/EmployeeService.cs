using EmployeeApi.Dtos;
using EmployeeApi.Models;
using EmployeeApi.Repositories;
using EmployeeApi.FileParsing;

namespace EmployeeApi.Services;

public class EmployeeService(
    IEmployeeRepository repo,
    IEmployeeFileParserFactory parserFactory,
    IAppLogger logger
) : IEmployeeService
{
    private readonly IEmployeeRepository _repo = repo;
    private readonly IEmployeeFileParserFactory _factory = parserFactory;
    private readonly IAppLogger _logger = logger;

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var list = await _repo.ListAsync();
        return list.Select(MapToDto).ToList();
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : MapToDto(e);
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeDto dto)
    {
        var entity = MapToEntity(dto);
        entity.Id = 0;
        await _repo.AddAsync(entity);
        _logger.Log($"Created employee {entity.Email}");
        return MapToDto(entity);
    }

    public async Task UpdateAsync(int id, EmployeeDto dto)
    {
        var existing = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Not found");
        existing.FirstName = dto.FirstName;
        existing.LastName = dto.LastName;
        existing.Email = dto.Email;
        existing.Department = dto.Department;
        existing.Salary = dto.Salary;
        existing.HireDate = dto.HireDate;
        existing.IsActive = dto.IsActive;
        await _repo.UpdateAsync(existing);
        _logger.Log($"Updated employee {existing.Email}");
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Not found");
        await _repo.DeleteAsync(existing);
        _logger.Log($"Deleted employee {existing.Email}");
    }

    public async Task<int> ImportAsync(Stream fileStream, string contentTypeOrExt)
    {
        var parser = _factory.Resolve(contentTypeOrExt);
        var items = await parser.ParseAsync(fileStream);

        int upserted = 0;
        foreach (var item in items)
        {
            var existing = await _repo.GetByEmailAsync(item.Email);
            if (existing is null)
            {
                await _repo.AddAsync(item);
            }
            else
            {
                existing.FirstName = item.FirstName;
                existing.LastName = item.LastName;
                existing.Department = item.Department;
                existing.Salary = item.Salary;
                existing.HireDate = item.HireDate;
                existing.IsActive = item.IsActive;
                await _repo.UpdateAsync(existing);
            }
            upserted++;
        }
        _logger.Log($"Imported {upserted} employees");
        return upserted;
    }

    public async Task<(string fileName, byte[] bytes)> ExportAsync(string format)
    {
        format = (format ?? "csv").ToLowerInvariant();
        if (format is not ("csv" or "json")) format = "csv";

        var all = await _repo.ListAsync();
        if (format == "json")
        {
            var json = System.Text.Json.JsonSerializer.Serialize(all);
            return ($"employees_{DateTime.UtcNow:yyyyMMddHHmmss}.json", System.Text.Encoding.UTF8.GetBytes(json));
        }
        else
        {
            using var ms = new MemoryStream();
            using var writer = new StreamWriter(ms);
            await writer.WriteLineAsync("FirstName,LastName,Email,Department,Salary,HireDate,IsActive");
            foreach (var e in all)
            {
                var line = $"{e.FirstName},{e.LastName},{e.Email},{e.Department},{e.Salary},{e.HireDate:O},{e.IsActive}";
                await writer.WriteLineAsync(line);
            }
            await writer.FlushAsync();
            return ($"employees_{DateTime.UtcNow:yyyyMMddHHmmss}.csv", ms.ToArray());
        }
    }

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Department = e.Department,
        Salary = e.Salary,
        HireDate = e.HireDate,
        IsActive = e.IsActive
    };

    private static Employee MapToEntity(EmployeeDto d) => new()
    {
        Id = d.Id,
        FirstName = d.FirstName,
        LastName = d.LastName,
        Email = d.Email,
        Department = d.Department,
        Salary = d.Salary,
        HireDate = d.HireDate,
        IsActive = d.IsActive
    };
}
