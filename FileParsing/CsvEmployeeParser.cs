using CsvHelper;
using CsvHelper.Configuration;
using EmployeeApi.Models;
using System.Globalization;

namespace EmployeeApi.FileParsing;

public class CsvEmployeeParser : IEmployeeFileParser
{
    public async Task<List<Employee>> ParseAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            DetectDelimiter = true
        };
        using var csv = new CsvReader(reader, config);
        var records = new List<Employee>();
        await foreach (var rec in csv.GetRecordsAsync<dynamic>())
        {
            var e = new Employee
            {
                FirstName = rec.FirstName,
                LastName = rec.LastName,
                Email = rec.Email,
                Department = rec.Department,
                Salary = decimal.Parse(rec.Salary),
                HireDate = DateTime.Parse(rec.HireDate),
                IsActive = bool.Parse(rec.IsActive)
            };
            records.Add(e);
        }
        return records;
    }
}
