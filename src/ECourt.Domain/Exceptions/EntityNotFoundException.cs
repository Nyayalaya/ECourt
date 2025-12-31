using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.Exceptions
{
    public sealed class EntityNotFoundException:DomainException
    {
        public EntityNotFoundException(string entityName, Guid id)
            : base($"{entityName} with id {id} was not found") { }
    }
}
