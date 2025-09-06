using EmployeeApi.Models;

namespace EmployeeApi.FileParsing;

public interface IEmployeeFileParser
{
    Task<List<EmployeeApi.Models.Employee>> ParseAsync(Stream stream);
}
