namespace EmployeeApi.FileParsing;

public class EmployeeFileParserFactory(
    IServiceProvider sp
) : IEmployeeFileParserFactory
{
    private readonly IServiceProvider _sp = sp;

    public IEmployeeFileParser Resolve(string contentTypeOrExt)
    {
        var key = (contentTypeOrExt ?? "").ToLowerInvariant();
        if (key.Contains("json") || key.EndsWith(".json")) return (IEmployeeFileParser)_sp.GetService(typeof(JsonEmployeeParser))!;
        // default to CSV
        return (IEmployeeFileParser)_sp.GetService(typeof(CsvEmployeeParser))!;
    }
}
