using ECourt.Domain.Enums;
using ECourt.Domain.Shared;
using ECourt.Domain.ValueObjects;

namespace ECourt.Domain.Entities
{
    public class IndividualProfile : Entity
    {
        public UserRole Role { get; set; }
        public PersonalInfo PersonalInfo { get; private set; }
        public ProfessionalInfo? ProfessionalInfo { get; private set; }
        private IndividualProfile() { }
        public IndividualProfile(PersonalInfo personalInfo)
        {
            PersonalInfo = personalInfo;
        }
        public void UpdateProfessionalInfo(ProfessionalInfo info)
        {
            ProfessionalInfo = info;
        }
    }
}
