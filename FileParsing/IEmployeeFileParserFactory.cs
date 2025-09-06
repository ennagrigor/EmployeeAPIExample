namespace EmployeeApi.FileParsing;

public interface IEmployeeFileParserFactory
{
    IEmployeeFileParser Resolve(string contentTypeOrExt);
}
