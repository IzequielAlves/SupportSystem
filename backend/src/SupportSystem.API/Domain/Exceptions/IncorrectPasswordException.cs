namespace SupportSystem.API.Domain.Exceptions
{
    public class IncorrectPasswordException : Exception
    {
        public IncorrectPasswordException() : base("Incorrect password") { }
    }
}
