using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Commands.UploadProject
{
    public record UploadProjectCommand( Guid ProjectId, Guid UserId, IFormFile File ) : IRequest<UploadProjectResponse>;
    public record UploadProjectResponse(
    bool Success,
    Guid? AnalysisId,
    string Message,
    string? AnalysisResult = null);
}
