namespace SupportSystem.API.Domain.Entities.Exceptions
{
    public class IncorrectPasswordException : Exception
    {
        public IncorrectPasswordException() : base("Incorrect password") { }
    }
}
