using SupportSystem.Domain.SmartEnums;

namespace SupportSystem.Domain.Entities.Identity 
{
    public class User 
    {
        public Guid Id { get; set; }
        public UserRoles Role { get; set; }
        public Guid Position { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PfpColor { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public bool Active { get; set; }
        public Position UserPosition = new();
    }
}