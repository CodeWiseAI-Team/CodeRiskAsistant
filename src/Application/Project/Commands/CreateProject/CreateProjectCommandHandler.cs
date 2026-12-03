using Application.Chat;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Commands.CreateProject
{
    public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateProjectCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(
            CreateProjectCommand request,
            CancellationToken cancellationToken)
        {
            var project = new Domain.Entities.Project
            {
                ProjectId = Guid.NewGuid(),
                ProjectName = request.ProjectName,
                UserId = request.UserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(project);

            await _context.SaveChangesAsync(cancellationToken);

            return project.ProjectId;
        }
    }
}
