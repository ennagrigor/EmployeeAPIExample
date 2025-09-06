using System.Text.Json;
using EmployeeApi.Models;

namespace EmployeeApi.FileParsing;

public class JsonEmployeeParser : IEmployeeFileParser
{
    public async Task<List<Employee>> ParseAsync(Stream stream)
    {
        var data = await JsonSerializer.DeserializeAsync<List<Employee>>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];
        return data;
    }
}