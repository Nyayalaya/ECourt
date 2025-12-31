using ECourt.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class UserHierarchyConfiguration : IEntityTypeConfiguration<UserHierarchy>
    {
        public void Configure(EntityTypeBuilder<UserHierarchy> builder)
        {
            builder.ToTable("UserHierarchy");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.AssignedAt)
                .IsRequired();

            // Supervisor relationship
            builder.HasOne(x => x.Supervisor)
                .WithMany(u => u.Subordinates)
                .HasForeignKey(x => x.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Subordinate relationship
            builder.HasOne(x => x.Subordinate)
                .WithMany(u => u.Supervisors)
                .HasForeignKey(x => x.SubordinateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.SupervisorId,
                x.SubordinateId,
                x.IsActive
            })
            .IsUnique()
            .HasFilter("[IsActive] = 1");
        }
    }

}
