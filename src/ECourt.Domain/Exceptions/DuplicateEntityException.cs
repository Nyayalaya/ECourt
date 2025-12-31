using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Exceptions
{
    public sealed class DuplicateEntityException:DomainException
    {
        public DuplicateEntityException(string entityName, string key)
           : base($"{entityName} with {key} already exists") { }
    }
}
