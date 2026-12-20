using Microsoft.AspNetCore.Identity;

namespace Wholesale.Domain.Entities.User
{
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole() { }
        public string? Description { get; set; }
        public ICollection<IdentityUserRole<string>> UserRoles { get; set; }

        public ICollection<Permission> Permissions { get; set; } = new List<Permission>();

    }
}
