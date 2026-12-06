using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Chat.Commands.CreateSession
{
    public class CreateSessionHandler : IRequestHandler<CreateSessionCommand,Guid>
    {
        private readonly IApplicationDbContext _context;
        public CreateSessionHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        

        public async Task<Guid> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(
                    p => p.ProjectId == request.ProjectId &&
                         p.UserId == request.UserId,
                    cancellationToken);

            if (project == null)
            {
                throw new UnauthorizedAccessException(
                    "Project not found or you do not have access to this project.");
            }

            var session = new ChatSession
            {
                SessionId = Guid.NewGuid(),
                UserId = request.UserId,
                ProjectId = request.ProjectId
            };

            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync(cancellationToken);

            return session.SessionId;
        }


    }
}
