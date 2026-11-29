namespace Application.Exceptions
{
    // La operación choca con el estado actual de los datos. Se traduce a 409.
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }
}
