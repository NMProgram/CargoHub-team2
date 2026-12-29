namespace API.Errors;

using Bogoware.Monads;

public class NotFoundError : Error
{
    private readonly string _err;

    public NotFoundError(string err)
    {
        _err = err;
    }

    public override string Message => _err;
}