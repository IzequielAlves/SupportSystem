namespace SupportSystem.API.Domain.Entities.Identity
{
    public class Position
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Hierarchy { get; set; }
        public List<PositionPermission> Permissions { get; set; } = new();
    }

    public class PositionPermission
    {
        public Guid PositionId { get; set; }
        public Guid DepartmentId { get; set; }
        public bool CanWork { get; set; }
        public bool CanManage { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanSpectate { get; set; }
        public bool CanRequest { get; set; }
    }
}
