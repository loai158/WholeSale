using Microsoft.AspNetCore.Identity;

namespace Wholesale.Domain.Entities.User
{
    public class ApplicationUser : IdentityUser
    {
        public UserDetails? UserDetails { get; set; }
        public string? ProfileImageUrl { get; private set; }
        public DateTime? LastForgetPasswordRequest { get; set; }
        public int LoginAttempts { get; set; }
        public ICollection<IdentityUserRole<string>> UserRoles { get; set; }
    }
}
