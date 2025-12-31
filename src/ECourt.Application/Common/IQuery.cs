using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace ECourt.Application.Common
{
    public interface IQuery<out TResponse> : IRequest<TResponse> { }
}
