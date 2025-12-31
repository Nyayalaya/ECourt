using ECourt.Domain.Entities;
using ECourt.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class PermissionConfiguration :
    IEntityTypeConfiguration<SystemPermission>,
    IEntityTypeConfiguration<RolePermission>,
    IEntityTypeConfiguration<UserPermission>
    {
        public void Configure(EntityTypeBuilder<SystemPermission> entity)
        {
            entity.ToTable("SystemPermissions");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.PermissionCode).IsUnique();
            entity.Property(e => e.Module).HasConversion<int>();
            entity.Property(e => e.Action).HasConversion<int>();
            entity.Property(e => e.Scope).HasConversion<int>();
        }

        public void Configure(EntityTypeBuilder<RolePermission> entity)
        {
            entity.ToTable("RolePermissions");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RoleId, e.PermissionId }).IsUnique();
        }

        public void Configure(EntityTypeBuilder<UserPermission> entity)
        {
            entity.ToTable("UserPermissions");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.UserId, e.PermissionId }).IsUnique();

            entity.HasOne<ApplicationUser>()
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId);
        }
    }
}
