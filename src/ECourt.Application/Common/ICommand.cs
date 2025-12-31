
using MediatR;
using System.Windows.Input;
namespace ECourt.Application.Common
{
    public interface ICommand { }
    public interface ICommand<out TResponse> : IRequest<TResponse>,ICommand { }
   
}
