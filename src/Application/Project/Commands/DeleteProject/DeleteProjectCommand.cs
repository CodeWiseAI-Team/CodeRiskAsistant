
using MediatR;

namespace Application.Project.Commands.DeleteProject
{
    public record DeleteProjectCommand(Guid ProjectId, Guid UserId)
        : IRequest<bool>;
}
