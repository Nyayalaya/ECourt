using ECourt.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Infrastructure.Services
{
    public class DateTimeService : IDateTime
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
