using Wholesale.Domain.Entities.Common;
using Wholesale.Domain.Enum.User;

namespace Wholesale.Domain.Entities.User
{
    public class UserDetails : BaseEntity
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string FullAddress { get; private set; }
        public string ExtraPhone { get; private set; }
        public string NationalId { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public UserType Type { get; private set; }
        public bool IsActive { get; private set; }
        public string UserId { get; private set; }
        public ApplicationUser? User { get; private set; }

        // Parameterless constructor for Entity Framework
        public UserDetails() { }

        // Constructor for manual creation
        public void CreateUserDetails(string firstName, string lastName, string fullAddress, string extraPhone, string nationalId, DateTime dateOfBirth, UserType type, bool isActive, string userId, DateTime? accountCreatedAt)
        {
            FirstName = firstName;
            LastName = lastName;
            FullAddress = fullAddress;
            ExtraPhone = extraPhone;
            NationalId = nationalId;
            DateOfBirth = dateOfBirth;
            Type = type;
            IsActive = isActive;
            UserId = userId;
        }

        // Update methods for encapsulation
        public void UpdateUserType(UserType newType)
        {
            Type = newType;
        }
        public void UpdateIsActive(bool isActive)
        {
            IsActive = isActive;
        }
        public void UpdatePersonalInfo(string firstName, string lastName, string fullAddress, string extraPhone, string nationalId, DateTime dateOfBirth)
        {
            FirstName = firstName;
            LastName = lastName;
            FullAddress = fullAddress;
            ExtraPhone = extraPhone;
            NationalId = nationalId;
            DateOfBirth = dateOfBirth;
        }
    }
}
