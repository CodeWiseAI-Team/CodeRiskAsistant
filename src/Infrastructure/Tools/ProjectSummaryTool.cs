
using System.ComponentModel;
using System.Text.Json;
using Application.Chat;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tools
{
    public class ProjectSummaryTool
    {
        private readonly IApplicationDbContext _context;

        public ProjectSummaryTool(IApplicationDbContext context)
        {
            _context = context;
        }

        [Description("Get a summary of the latest completed code analysis for a project. Returns file count, method count, complex method count, long method count and file details.")]
        public async Task<string> GetProjectSummary(Guid projectId)
        {
            var analysis = await _context.Analyses
                .AsNoTracking()
                .Where(a => a.ProjectId == projectId && a.Status == "Completed")
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync(CancellationToken.None);

            if (analysis == null || string.IsNullOrWhiteSpace(analysis.AnalysisResult))
            {
                return "Bu proje için tamamlanmış bir analiz bulunamadı.";
            }

            try
            {
                using var document = JsonDocument.Parse(analysis.AnalysisResult);

                var root = document.RootElement;
                var summary = root.GetProperty("summary");

                var fileCount = summary.GetProperty("file_count").GetInt32();
                var methodCount = summary.GetProperty("method_count").GetInt32();
                var complexMethodCount = summary.GetProperty("complex_method_count").GetInt32();
                var longMethodCount = summary.GetProperty("long_method_count").GetInt32();
                var longFileCount = summary.GetProperty("long_file_count").GetInt32();

                return $"""
            Project Analysis Summary:
            Analysis ID: {analysis.AnalysisId}
            File count: {fileCount}
            Method count: {methodCount}
            Complex method count: {complexMethodCount}
            Long method count: {longMethodCount}
            Long file count: {longFileCount}
            """;
            }
            catch (JsonException)
            {
                return "Analiz sonucu geçerli bir JSON formatında değil.";
            }
            catch (KeyNotFoundException)
            {
                return "Analiz sonucunda beklenen özet bilgileri bulunamadı.";
            }
        }
    }
}
