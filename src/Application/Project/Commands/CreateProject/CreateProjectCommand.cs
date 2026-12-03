using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Commands.CreateProject
{
    public record CreateProjectCommand(string ProjectName, Guid UserId) : IRequest<Guid>;
}
