
using Application.Chat;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Project.Commands.DeleteProject
{
    public class DeleteProjectCommandHandler
        : IRequestHandler<DeleteProjectCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteProjectCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(
            DeleteProjectCommand request,
            CancellationToken cancellationToken)
        {
            var project = await _context.Projects
                .Include(p => p.Analyses)
                .FirstOrDefaultAsync(
                    p => p.ProjectId == request.ProjectId &&
                         p.UserId == request.UserId,
                    cancellationToken);

            if (project == null)
                return false;

            var uploadPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads");

            foreach (var analysis in project.Analyses)
            {
                var filePath = Path.Combine(
                    uploadPath,
                    analysis.StoredFileName);

                if (File.Exists(filePath))
                    File.Delete(filePath);
            }

            _context.Projects.Remove(project);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
