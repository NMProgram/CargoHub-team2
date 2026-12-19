namespace API.Services;

using Bogoware.Monads;

public class ConflictError : Error
{
    private readonly string _err;

    public ConflictError(string err)
    {
        _err = err;
    }

    public override string Message => _err;
}