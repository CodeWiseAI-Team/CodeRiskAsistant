using Application.Project.Commands.UploadProject;
using Application.Project.Commands.CreateProject;
using Application.Project.Queries.GetProjects;
using Application.Project.Queries.GetAnalysis;
using Application.Project.Queries.GetProjectAnalyses;
using Application.Project.Commands.DeleteProject;
using Application.Project.Commands.DeleteAnalysis;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace web.api.Controllers
{
    [Route("projects")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request, CancellationToken ct)
        {
            var userId = Guid.Parse( User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var projectId = await _mediator.Send(new CreateProjectCommand(request.ProjectName, userId),ct);

            return Ok(projectId);
        }


        [HttpGet]
        public async Task<IActionResult> GetProjects(CancellationToken ct)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)! );

            var projects = await _mediator.Send( new GetProjectsQuery(userId),ct);

            return Ok(projects);
        }

        [HttpPost("{projectId:guid}/upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(52 * 1024 * 1024)]
        public async Task<IActionResult> UploadProject(Guid projectId, IFormFile file,CancellationToken ct)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var result = await _mediator.Send(
                new UploadProjectCommand(projectId, userId, file),
                ct);

            if (result.Success)
                return Ok(result);

            if (result.Message == "Project not found.")
                return NotFound(result);

            if (result.Message.Contains("50 MB"))
                return StatusCode(413, result);

            return BadRequest(result);
        }



        [HttpGet("{projectId:guid}/analyses/{analysisId:guid}")]
        public async Task<IActionResult> GetAnalysis( Guid projectId, Guid analysisId, CancellationToken ct)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var result = await _mediator.Send(
                new GetAnalysisQuery(projectId, analysisId, userId),
                ct);

            if (result == null)
                return NotFound(new { message = "Analysis not found." });

            return Ok(result);
        }


        [HttpGet("{projectId:guid}/analyses")]
        public async Task<IActionResult> GetProjectAnalyses( Guid projectId, CancellationToken ct)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var result = await _mediator.Send(
                new GetProjectAnalysesQuery(projectId, userId),
                ct);

            return Ok(result);
        }



        [HttpDelete("{projectId:guid}")]
        public async Task<IActionResult> DeleteProject(
            Guid projectId,
            CancellationToken ct)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var result = await _mediator.Send(
                new DeleteProjectCommand(projectId, userId),
                ct);

            if (!result)
                return NotFound(new { message = "Project not found." });

            return Ok(new { message = "Project and its analyses deleted successfully." });
        }



        [HttpDelete("{projectId:guid}/analyses/{analysisId:guid}")]
        public async Task<IActionResult> DeleteAnalysis(
            Guid projectId,
            Guid analysisId,
            CancellationToken ct)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var result = await _mediator.Send(
                new DeleteAnalysisCommand(projectId, analysisId, userId),
                ct);

            if (!result)
                return NotFound(new { message = "Analysis not found." });

            return Ok(new { message = "Analysis and its ZIP file deleted successfully." });
        }




    }

    public record CreateProjectRequest(string ProjectName);
}
