using System.Threading.Tasks;

namespace Llyr.Light;

internal interface IMessageHandler
{
    int Id { get; }

    Task<bool> TryHandleAsync(object message);
}
