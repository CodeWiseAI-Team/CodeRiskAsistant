
using MediatR;

namespace Application.Project.Commands.DeleteAnalysis
{
    public record DeleteAnalysisCommand(
        Guid ProjectId,
        Guid AnalysisId,
        Guid UserId
    ) : IRequest<bool>;
}
