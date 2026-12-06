using System.ComponentModel;
using System.Text.Json;
using Application.Chat;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tools
{
    public class TopRiskyMethodsTool
    {
        private readonly IApplicationDbContext _context;

        public TopRiskyMethodsTool(IApplicationDbContext context)
        {
            _context = context;
        }

        [Description("Get the top risky methods from the latest completed project analysis. Returns method names, file paths, cyclomatic complexity, line counts and warning information. Does not calculate a risk score.")]
        public async Task<string> GetTopRiskyMethods(
            Guid projectId,
            int top = 5)
        {
            if (top < 1 || top > 20)
            {
                return "Top değeri 1 ile 20 arasında olmalıdır.";
            }

            var analysis = await _context.Analyses
                .AsNoTracking()
                .Where(a =>
                    a.ProjectId == projectId &&
                    a.Status == "Completed")
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();

            if (analysis == null ||
                string.IsNullOrWhiteSpace(analysis.AnalysisResult))
            {
                return "Bu proje için tamamlanmış bir analiz bulunamadı.";
            }

            try
            {
                using var document =
                    JsonDocument.Parse(analysis.AnalysisResult);

                var root = document.RootElement;

                if (!root.TryGetProperty("methods", out var methods))
                {
                    return "Analiz sonucunda metot bilgileri bulunamadı.";
                }

                var riskyMethods = methods
                    .EnumerateArray()
                    .Select(method => new
                    {
                        File = method.GetProperty("file").GetString(),
                        Name = method.GetProperty("method").GetString(),
                        Complexity = method.GetProperty(
                            "cyclomatic_complexity").GetInt32(),
                        Lines = method.GetProperty("lines").GetInt32(),
                        ComplexityWarning = method.GetProperty(
                            "complexity_warning").GetBoolean(),
                        LongMethodWarning = method.GetProperty(
                            "long_method_warning").GetBoolean()
                    })
                    .OrderByDescending(m =>
                        m.ComplexityWarning || m.LongMethodWarning)
                    .ThenByDescending(m => m.Complexity)
                    .ThenByDescending(m => m.Lines)
                    .Take(top)
                    .ToList();

                if (riskyMethods.Count == 0)
                {
                    return "Analiz sonucunda metot bulunamadı.";
                }

                var result = new System.Text.StringBuilder();

                result.AppendLine("Top Risky Methods");
                result.AppendLine(
                    $"Analysis ID: {analysis.AnalysisId}");

                foreach (var method in riskyMethods)
                {
                    result.AppendLine();
                    result.AppendLine($"Method: {method.Name}");
                    result.AppendLine($"File: {method.File}");
                    result.AppendLine(
                        $"Cyclomatic Complexity: {method.Complexity}");
                    result.AppendLine($"Lines: {method.Lines}");
                    result.AppendLine(
                        $"Complexity Warning: {method.ComplexityWarning}");
                    result.AppendLine(
                        $"Long Method Warning: {method.LongMethodWarning}");
                }

                return result.ToString();
            }
            catch (JsonException)
            {
                return "Analiz sonucu geçerli bir JSON formatında değil.";
            }
            catch (KeyNotFoundException)
            {
                return "Analiz sonucunda beklenen metot bilgileri bulunamadı.";
            }
        }
    }
}
