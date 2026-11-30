namespace SupportSystem.API.Domain.Entities.Exceptions
{
    public sealed class NotFoundException : Exception
    {
        public NotFoundException(string entry) : base($"{entry} not found on database") { } 
    }
}
