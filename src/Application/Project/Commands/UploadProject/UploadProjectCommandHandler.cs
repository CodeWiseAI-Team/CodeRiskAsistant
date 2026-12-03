using Application.Chat;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Analysis;
using System.IO.Compression;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Commands.UploadProject
{
    public class UploadProjectHandler
      : IRequestHandler<UploadProjectCommand, UploadProjectResponse>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICodeAnalysisService _codeAnalysisService;
        public UploadProjectHandler(IApplicationDbContext context, ICodeAnalysisService codeAnalysisService)
        {
            _context = context;
            _codeAnalysisService = codeAnalysisService;
        }

        public async Task<UploadProjectResponse> Handle( UploadProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(
                    p => p.ProjectId == request.ProjectId
                    && p.UserId == request.UserId,
                    cancellationToken);


            const long maxFileSize = 50 * 1024 * 1024;
            const int maxEntryCount = 1000;
            const long maxEntrySize = 50 * 1024 * 1024;
            const long maxTotalUncompressedSize = 200 * 1024 * 1024;

            if (project == null)
                return new UploadProjectResponse(
                    false, null, "Project not found.");

            if (request.File == null || request.File.Length == 0)
                return new UploadProjectResponse(
                    false, null, "File is empty.");

            if (!Path.GetExtension(request.File.FileName)
                .Equals(".zip", StringComparison.OrdinalIgnoreCase))
                return new UploadProjectResponse(
                    false, null, "Only ZIP files are allowed.");
            try
            {
                await using var stream = request.File.OpenReadStream();

                using var archive = new ZipArchive(
                    stream,
                    ZipArchiveMode.Read,
                    leaveOpen: true);

                if (archive.Entries.Count == 0)
                    return new UploadProjectResponse(
                        false, null, "ZIP file is empty.");

                if (archive.Entries.Count > maxEntryCount)
                    return new UploadProjectResponse(
                        false, null, "ZIP file contains too many entries.");

                long totalUncompressedSize = 0;

                foreach (var entry in archive.Entries)
                {
                    // Zip Slip kontrolü
                    var entryPath = entry.FullName.Replace('\\', '/');

                    var pathParts = entryPath.Split('/');

                    if (entryPath.StartsWith('/') ||
                        entryPath.Contains(':') ||
                        entryPath.Contains('\0') ||
                        pathParts.Any(part => part == ".."))
                    {
                        return new UploadProjectResponse(
                            false,
                            null,
                            "ZIP contains an unsafe file path.");
                    }

                    // Tek dosya boyutu kontrolü
                    if (entry.Length > maxEntrySize)
                        return new UploadProjectResponse(
                            false, null, "A file inside ZIP exceeds the size limit.");

                    // Toplam açılmış boyut kontrolü
                    totalUncompressedSize += entry.Length;

                    if (totalUncompressedSize > maxTotalUncompressedSize)
                        return new UploadProjectResponse(
                            false, null, "Total uncompressed size exceeds the limit.");
                }
            }
            catch (InvalidDataException)
            {
                return new UploadProjectResponse(
                    false, null, "Invalid ZIP file.");
            }

        

            if (request.File.Length > maxFileSize)
                return new UploadProjectResponse(
                    false, null, "File size cannot exceed 50 MB.");

            var uploadPath = Path.Combine( Directory.GetCurrentDirectory(), "Uploads");

            Directory.CreateDirectory(uploadPath);

            var storedFileName = $"{Guid.NewGuid()}.zip";

            var filePath = Path.Combine(uploadPath, storedFileName);

            try
            {
                await using (var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write))
                {
                    await request.File.CopyToAsync(
                        stream,
                        cancellationToken);
                }
                var analysis = new Domain.Entities.Analysis
                {
                    AnalysisId = Guid.NewGuid(),
                    ProjectId = request.ProjectId,
                    OriginalFileName = Path.GetFileName(request.File.FileName),
                    StoredFileName = storedFileName,
                    Status = "Processing",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Analyses.Add(analysis);
                await _context.SaveChangesAsync(cancellationToken);

                var analysisResult = await _codeAnalysisService.AnalyzeAsync(
                    request.File, cancellationToken);

                analysis.Status = "Completed";
                analysis.AnalysisResult = analysisResult;

                await _context.SaveChangesAsync(cancellationToken);

                return new UploadProjectResponse(
                 true,
                 analysis.AnalysisId,
                 "File uploaded and analyzed successfully.",
                 analysisResult);
            }
            catch (Exception ex)
            {
                var analysis = await _context.Analyses
                    .FirstOrDefaultAsync(
                        a => a.StoredFileName == storedFileName,
                        cancellationToken);

                if (analysis != null)
                {
                    analysis.Status = "Failed";
                    await _context.SaveChangesAsync(cancellationToken);

                    return new UploadProjectResponse(
                        false,
                        analysis.AnalysisId,
                        $"Analysis failed: {ex.Message}");
                }

                throw;
            }
        }
    }
}
