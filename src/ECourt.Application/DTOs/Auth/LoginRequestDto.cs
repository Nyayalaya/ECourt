using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Application.DTOs.Auth
{
    public record LoginRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
