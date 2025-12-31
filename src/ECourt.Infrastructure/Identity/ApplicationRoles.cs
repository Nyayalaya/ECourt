using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Identity
{
    public static class ApplicationRoles
    {
        // Public Roles
        public const string Lawyer = "Lawyer";
        public const string Corporate = "Corporate";
        public const string Associate = "Associate";
        public const string Clerk = "Clerk";
        

        public static string[] GetAllRoles() => new[]
        {
            Lawyer, Corporate, Associate, Clerk
        };

        public static string GetRoleName(RegisterType role)
        {
            return role switch
            {
                RegisterType.Lawyer => Lawyer,
                RegisterType.Corporate => Corporate,
                _ => throw new ArgumentException("Invalid public role")
            };
        }

        public static string GetRoleName(UserRole role)
        {
            return role switch
            {
                UserRole.Lawyer => Lawyer,
                UserRole.Associate => Associate,
                UserRole.Clerk => Clerk,
                _ => throw new ArgumentException("Invalid internal role")
            };
        }
    }
}
