using ECourt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECourt.Infrastructure.DependencyInjection.Configurations
{
    public class UserProfileConfiguration 
        : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.UserType)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(p => p.ProfilePictureUrl)
                   .HasMaxLength(500);

            builder.Property(p => p.IsProfileComplete)
                   .IsRequired();

            // ---------------------------
            // Individual Profile (OWNED)
            // ---------------------------
            builder.OwnsOne(p => p.IndividualProfile, ip =>
            {
                ip.ToTable("IndividualProfiles");

                ip.Property(x => x.Role)
                  .HasConversion<int>()
                  .IsRequired();

                // -------- PersonalInfo (nested VO)
                ip.OwnsOne(x => x.PersonalInfo, pi =>
                {
                    pi.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
                    pi.Property(p => p.MiddleName).HasMaxLength(100);
                    pi.Property(p => p.LastName).HasMaxLength(100).IsRequired();
                    pi.Property(p => p.DateOfBirth).IsRequired();
                    pi.Property(p => p.Gender).HasConversion<int>().IsRequired();
                });

                // -------- ProfessionalInfo (optional VO)
                ip.OwnsOne(x => x.ProfessionalInfo, prof =>
                {
                    prof.Property(p => p.RegistrationNumber).HasMaxLength(20);
                    prof.Property(p => p.PracticeArea).HasMaxLength(100);
                    prof.Property(p => p.ExperienceYears);
                });
            });

            // ---------------------------
            // Corporate Profile (OWNED)
            // ---------------------------
            builder.OwnsOne(p => p.CorporateProfile, cp =>
            {
                cp.ToTable("CorporateProfiles");

                cp.OwnsOne(x => x.CompanyInfo, ci =>
                {
                    ci.Property(c => c.CompanyName)
                      .HasMaxLength(200)
                      .IsRequired();

                    ci.Property(c => c.RegistrationNumber)
                      .HasMaxLength(100)
                      .IsRequired();

                    ci.Property(c => c.IncorporationDate);

                    ci.Property(c => c.GstNumber)
                      .HasMaxLength(50);
                });
            });

            // ---------------------------
            // Contact Info (collection)
            // ---------------------------
            builder.OwnsMany(p => p.ContactInfo, contact =>
            {
                contact.ToTable("UserContactInfo");
                contact.WithOwner().HasForeignKey("UserProfileId");
                contact.HasKey(c => c.Id);

                contact.Property(c => c.Type).HasConversion<int>().IsRequired();
                contact.Property(c => c.Value).HasMaxLength(200).IsRequired();
                contact.Property(c => c.IsPrimary).IsRequired();
            });

            // ---------------------------
            // Addresses (collection)
            // ---------------------------
            builder.OwnsMany(p => p.Addresses, address =>
            {
                address.ToTable("UserAddresses");
                address.WithOwner().HasForeignKey("UserProfileId");
                address.HasKey(a => a.Id);

                address.Property(a => a.Type).HasConversion<int>().IsRequired();
                address.Property(a => a.AddressLine1).HasMaxLength(500).IsRequired();
                address.Property(a => a.City).HasMaxLength(100).IsRequired();
                address.Property(a => a.State).HasMaxLength(100).IsRequired();
                address.Property(a => a.Country).HasMaxLength(100).IsRequired();
                address.Property(a => a.IsPrimary).IsRequired();
            });
        }
    }
}
