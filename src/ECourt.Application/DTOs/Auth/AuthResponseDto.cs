using ECourt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs.Auth
{
    public record AuthResponseDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsProfileComplete { get; set; }
    }
}
