namespace Application.Exceptions
{
    // El recurso pedido no existe. El manejador global la traduce a 404.
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
