using ECourt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class MasterTypeConfiguration : IEntityTypeConfiguration<MasterType>
    {
        public void Configure(EntityTypeBuilder<MasterType> builder)
        {
            builder.ToTable("MasterTypes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            // Value Object - MasterTypeCode
            builder.OwnsOne(x => x.Code, codeBuilder =>
            {
                codeBuilder.Property(c => c.Value)
                    .HasColumnName("Code")
                    .HasMaxLength(50)
                    .IsRequired();

                codeBuilder.HasIndex(c => c.Value)
                    .IsUnique()
                    .HasDatabaseName("IX_MasterTypes_Code");
            });

            builder.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.Category)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.Property(x => x.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasMany(x => x.AttributeDefinitions)
                .WithOne()
                .HasForeignKey(a => a.MasterTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Query Filter for soft delete
            builder.HasQueryFilter(x => !x.IsDeleted);

            // Indexes
            builder.HasIndex(x => x.Category);
            builder.HasIndex(x => x.IsActive);
            builder.HasIndex(x => x.DisplayOrder);
        }
    }
}
