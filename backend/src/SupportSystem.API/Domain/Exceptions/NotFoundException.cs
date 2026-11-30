namespace SupportSystem.API.Domain.Exceptions
{
    public sealed class NotFoundException : Exception
    {
        public NotFoundException(string entry) : base($"{entry} not found on database") { } 
    }
}
