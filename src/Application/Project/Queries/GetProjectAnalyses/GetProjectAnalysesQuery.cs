using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Queries.GetProjectAnalyses
{
    public record GetProjectAnalysesQuery(
       Guid ProjectId,
       Guid UserId
   ) : IRequest<List<ProjectAnalysisDto>>;

    public record ProjectAnalysisDto(
        Guid AnalysisId,
        string OriginalFileName,
        string Status,
        DateTime CreatedAt
    );
}
