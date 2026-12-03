using Application.Chat;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Project.Queries.GetAnalysis
{
    public class GetAnalysisQueryHandler
        : IRequestHandler<GetAnalysisQuery, AnalysisDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetAnalysisQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AnalysisDto?> Handle(
            GetAnalysisQuery request,
            CancellationToken cancellationToken)
        {
            var analysis = await _context.Analyses
                .Where(a =>
                    a.AnalysisId == request.AnalysisId &&
                    a.ProjectId == request.ProjectId &&
                    a.Project.UserId == request.UserId)
                .Select(a => new AnalysisDto(
                    a.AnalysisId,
                    a.ProjectId,
                    a.OriginalFileName,
                    a.Status,
                    a.CreatedAt,
                    a.AnalysisResult
                ))
                .FirstOrDefaultAsync(cancellationToken);

            return analysis;
        }
    }
}