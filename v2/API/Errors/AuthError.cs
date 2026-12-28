namespace API.Errors;

using Bogoware.Monads;

public class AuthError : Error
{
    private readonly string _err;

    public AuthError(string err)
    {
        _err = err;
    }

    public override string Message => _err;
}