using ECourt.Domain.Shared;
using ECourt.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Entities
{
    public class CorporateProfile : Entity
    {
        public CompanyInfo CompanyInfo { get; private set; }

        private CorporateProfile() { }

        public CorporateProfile(CompanyInfo companyInfo)
        {
            CompanyInfo = companyInfo;
        }

        public void UpdateCompanyInfo(CompanyInfo info)
        {
            CompanyInfo = info;
        }
    }
}
