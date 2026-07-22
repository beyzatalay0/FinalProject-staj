namespace Core.Utilities.Results;

//temel voidler icin baslangıc
public interface IResult
{
    bool Success { get; }
    
    string Message { get; }
}