using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Application.Chat.Commands.SendMessage
{
    public record SendMessageCommand(Guid SessionId, string Message, Guid UserId, SelectedMethodRequest? SelectedMethod = null) : IRequest<IAsyncEnumerable<string>>;

}
