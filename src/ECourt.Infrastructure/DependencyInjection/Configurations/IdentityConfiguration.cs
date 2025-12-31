using ECourt.Domain.Entities;
using ECourt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class IdentityConfiguration :
    IEntityTypeConfiguration<ApplicationUser>,
    IEntityTypeConfiguration<IdentityUserRole<Guid>>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // ✅ KEEP DEFAULT AspNetUsers
            builder.Property(e => e.UserType)
                   .HasConversion<int>();

            builder.HasOne(u => u.Profile)
                .WithOne()
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
        {
            // ✅ KEEP DEFAULT AspNetUserRoles
            builder.HasKey(x => new { x.UserId, x.RoleId });
        }
    }
}
