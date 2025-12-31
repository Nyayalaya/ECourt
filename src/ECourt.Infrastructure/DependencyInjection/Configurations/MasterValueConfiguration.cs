using ECourt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class MasterValueConfiguration : IEntityTypeConfiguration<MasterValue>
    {
        public void Configure(EntityTypeBuilder<MasterValue> builder)
        {
            builder.ToTable("MasterValues");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.AttributeDefinitionId)
                .IsRequired();

            builder.Property(x => x.Value)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.DisplayText)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.IsDefault)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.Property(x => x.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Query Filter
            builder.HasQueryFilter(x => !x.IsDeleted);

            // Indexes
            builder.HasIndex(x => new { x.AttributeDefinitionId, x.Value })
                .IsUnique()
                .HasDatabaseName("IX_MasterValues_AttributeDefinitionId_Value");

            builder.HasIndex(x => x.IsActive);
            builder.HasIndex(x => x.DisplayOrder);
        }
    }
}
