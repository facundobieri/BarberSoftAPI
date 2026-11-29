namespace Application.Exceptions
{
    // Se violó una regla de negocio o el pedido es inválido. Se traduce a 400.
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
