using Application.Chat;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Chat.Commands.CreateSession;
using Application.Chat.Commands.SendMessage;
using Application.Chat.Queries.GetMessage;
using Application.Chat.Queries.GetSession;
using Application.Chat.Commands.DeleteSession;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace web.api.Controllers
{
    [Route("chat")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ChatController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("sessions")]
        public async Task<IActionResult> CreateSession( [FromBody] CreateSessionRequest request, CancellationToken ct)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var sessionId = await _mediator.Send(
                new CreateSessionCommand(userId, request.ProjectId), ct);

            return Ok(sessionId);
        }

        [HttpPost]
        public async Task Chat(SendMessageCommand command,CancellationToken ct)
        {

            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            command = command with
            {
                UserId = userId
            };

            var result = await _mediator.Send(command, ct);
            await foreach (var sentence in result.WithCancellation(ct))
            {
                await Response.WriteAsync($"data: {sentence}\n\n", ct);
                await Response.Body.FlushAsync(ct); 
            }
            await Response.WriteAsync("data: [DONE]\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }

        [HttpGet("sessions/{sessionId}/messages")]
        public async Task<IActionResult> GetMessages(Guid sessionId,CancellationToken ct)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var messages =await _mediator.Send(new GetMessageQuery(sessionId,userId),ct);
            return Ok(messages);
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetSessions(CancellationToken ct)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var sessions =await _mediator.Send(new GetSessionQuery(userId),ct);
            return Ok(sessions);
        }

        [HttpDelete("sessions/{sessionId}")]
        public async Task<IActionResult> DeleteSession(Guid sessionId,CancellationToken ct)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            await _mediator.Send(new DeleteSessionCommand(sessionId, userId),ct);
            return NoContent();
        }
    }

    public record CreateSessionRequest(Guid ProjectId);
}
