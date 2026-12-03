using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Queries.GetAnalysis
{
    public record GetAnalysisQuery(
        Guid ProjectId,
        Guid AnalysisId,
        Guid UserId
    ) : IRequest<AnalysisDto?>;

    public record AnalysisDto(
        Guid AnalysisId,
        Guid ProjectId,
        string OriginalFileName,
        string Status,
        DateTime CreatedAt,
        string? AnalysisResult
    );
}
