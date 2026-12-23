using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wholesale.Domain.Entities.User;

namespace Wholesale.Infrastructure.DbEntityConfig
{
    public class UserDetailsConfiguration : IEntityTypeConfiguration<UserDetails>
    {
        public void Configure(EntityTypeBuilder<UserDetails> entity)
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();

            // Configure one-to-one relationship with ApplicationUser
            entity.HasOne(e => e.User)
                .WithOne(u => u.UserDetails)
                .HasForeignKey<UserDetails>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
