using Application.Chat;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Application.Project.Queries.GetProjects
{

    public class GetProjectsHandler
        : IRequestHandler<GetProjectsQuery, List<ProjectDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetProjectsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectDto>> Handle(
            GetProjectsQuery request,
            CancellationToken cancellationToken)
        {
            var projects = await _context.Projects
                .Where(p => p.UserId == request.UserId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProjectDto(
                    p.ProjectId,
                    p.ProjectName,
                    p.CreatedAt
                ))
                .ToListAsync(cancellationToken);

            return projects;
        }
    }
}
