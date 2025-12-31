using ECourt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class MasterAttributeDefinitionConfiguration : IEntityTypeConfiguration<MasterAttributeDefinition>
    {
        public void Configure(EntityTypeBuilder<MasterAttributeDefinition> builder)
        {
            builder.ToTable("MasterAttributeDefinitions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.MasterTypeId)
                .IsRequired();

            builder.Property(x => x.AttributeKey)
                .HasMaxLength(100)
                .IsRequired();

            // Value Object - AttributeName
            builder.OwnsOne(x => x.AttributeName, nameBuilder =>
            {
                nameBuilder.Property(n => n.Value)
                    .HasColumnName("AttributeName")
                    .HasMaxLength(100)
                    .IsRequired();
            });

            builder.Property(x => x.DataType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.InputType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.IsRequired)
                .IsRequired();

            builder.Property(x => x.IsUnique)
                .IsRequired();

            builder.Property(x => x.DefaultValue)
                .HasMaxLength(500);

            builder.Property(x => x.PlaceholderText)
                .HasMaxLength(200);

            builder.Property(x => x.HelpText)
                .HasMaxLength(500);

            builder.Property(x => x.DisplayOrder)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.Property(x => x.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // Value Objects Collection - ValidationRules
            builder.OwnsMany(x => x.ValidationRules, rulesBuilder =>
            {
                rulesBuilder.ToTable("AttributeValidationRules");

                rulesBuilder.WithOwner()
                    .HasForeignKey("AttributeDefinitionId");

                rulesBuilder.Property<int>("Id")
                    .ValueGeneratedOnAdd();

                rulesBuilder.HasKey("Id");

                rulesBuilder.Property(r => r.RuleType)
                    .HasColumnName("RuleType")
                    .HasConversion<int>()
                    .IsRequired();

                rulesBuilder.Property(r => r.RuleValue)
                    .HasColumnName("RuleValue")
                    .HasMaxLength(500);

                rulesBuilder.Property(r => r.ErrorMessage)
                    .HasColumnName("ErrorMessage")
                    .HasMaxLength(500)
                    .IsRequired();
            });

            // Relationships
            builder.HasMany(x => x.MasterValues)
                .WithOne()
                .HasForeignKey(m => m.AttributeDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Query Filter
            builder.HasQueryFilter(x => !x.IsDeleted);

            // Indexes
            builder.HasIndex(x => new { x.MasterTypeId, x.AttributeKey })
                .IsUnique()
                .HasDatabaseName("IX_MasterAttributeDefinitions_MasterTypeId_AttributeKey");

            builder.HasIndex(x => x.IsActive);
            builder.HasIndex(x => x.DisplayOrder);
        }
    }
}
