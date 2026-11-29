namespace Application.Exceptions
{
    // No se pudo identificar al usuario (por ejemplo, token sin id válido). Se traduce a 401.
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }
}
