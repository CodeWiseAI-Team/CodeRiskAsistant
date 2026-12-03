using Application.Chat;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Project.Queries.GetProjectAnalyses
{
    public class GetProjectAnalysesQueryHandler
        : IRequestHandler<GetProjectAnalysesQuery, List<ProjectAnalysisDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetProjectAnalysesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectAnalysisDto>> Handle(
            GetProjectAnalysesQuery request,
            CancellationToken cancellationToken)
        {
            var analyses = await _context.Analyses
                .Where(a =>
                    a.ProjectId == request.ProjectId &&
                    a.Project.UserId == request.UserId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new ProjectAnalysisDto(
                    a.AnalysisId,
                    a.OriginalFileName,
                    a.Status,
                    a.CreatedAt
                ))
                .ToListAsync(cancellationToken);

            return analyses;
        }
    }
}