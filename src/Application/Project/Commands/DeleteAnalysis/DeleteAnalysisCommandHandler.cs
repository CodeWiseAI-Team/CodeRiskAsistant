
using Application.Chat;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Project.Commands.DeleteAnalysis
{
    public class DeleteAnalysisCommandHandler
        : IRequestHandler<DeleteAnalysisCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteAnalysisCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(
            DeleteAnalysisCommand request,
            CancellationToken cancellationToken)
        {
            var analysis = await _context.Analyses
                .FirstOrDefaultAsync(
                    a => a.AnalysisId == request.AnalysisId &&
                         a.ProjectId == request.ProjectId &&
                         a.Project.UserId == request.UserId,
                    cancellationToken);

            if (analysis == null)
                return false;

            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads",
                analysis.StoredFileName);

            if (File.Exists(filePath))
                File.Delete(filePath);

            _context.Analyses.Remove(analysis);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
