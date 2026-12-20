using Wholesale.Domain.Entities.Common;

namespace Wholesale.Domain.Entities.User
{
    public class Permission : BaseEntity
    {
        public string Name { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; }
        public ICollection<ApplicationRole> Roles { get; set; } = new List<ApplicationRole>();
        public void CreatePermission(string name, string displayName, string description)
        {
            Name = name;
            DisplayName = displayName;
            Description = description;
        }
        public void UpdatePermission(string name, string displayName, string description)
        {
            Name = name;
            DisplayName = displayName;
            Description = description;
        }
        public Permission() { }
    }
}
