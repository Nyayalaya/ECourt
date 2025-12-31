using ECourt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class PermissionAuditConfiguration : IEntityTypeConfiguration<PermissionAudit>
    {
        public void Configure(EntityTypeBuilder<PermissionAudit> builder)
        {
            builder.ToTable("PermissionAudits");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Action)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.PerformedByRole)
                .HasMaxLength(50);

            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a => a.PerformedBy);
            builder.HasIndex(a => a.PerformedAt);
        }
    }
}
