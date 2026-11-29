namespace Application.Exceptions
{
    // El usuario está autenticado pero no tiene permiso para la operación. Se traduce a 403.
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message) { }
    }
}
