using Application.Chat;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Tools
{
    public class GetMethodDetailsTool
    {
        private readonly IApplicationDbContext _context;

        public GetMethodDetailsTool(IApplicationDbContext context)
        {
            _context = context;
        }

        [Description("Get exact analysis metrics for a specific method. Identify the method using its analysis ID, file path, method name and start line. Returns actual complexity, line count and warning values from the saved analysis.")]
        public async Task<string> GetMethodDetails(
            Guid analysisId,
            Guid projectId,
            string filePath,
            string methodName,
            int startLine)
        {
            var analysis = await _context.Analyses
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.AnalysisId == analysisId &&
                    a.ProjectId == projectId &&
                    a.Status == "Completed");

            if (analysis == null ||
                string.IsNullOrWhiteSpace(analysis.AnalysisResult))
            {
                return "Belirtilen analiz bulunamadı veya tamamlanmamış.";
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

                var selectedMethod = methods
                    .EnumerateArray()
                    .FirstOrDefault(method =>
                        method.GetProperty("file").GetString() == filePath &&
                        method.GetProperty("method").GetString() == methodName &&
                        method.GetProperty("start_line").GetInt32() == startLine);

                if (selectedMethod.ValueKind == JsonValueKind.Undefined)
                {
                    return "Belirtilen metot bu analizde bulunamadı.";
                }

                var result = new StringBuilder();

                result.AppendLine("Selected Method Details");
                result.AppendLine($"Analysis ID: {analysis.AnalysisId}");
                result.AppendLine($"Method: {methodName}");
                result.AppendLine($"File: {filePath}");
                result.AppendLine(
                    $"Start Line: {selectedMethod.GetProperty("start_line").GetInt32()}");
                result.AppendLine(
                    $"End Line: {selectedMethod.GetProperty("end_line").GetInt32()}");
                result.AppendLine(
                    $"Lines: {selectedMethod.GetProperty("lines").GetInt32()}");
                result.AppendLine(
                    $"Cyclomatic Complexity: {selectedMethod.GetProperty("cyclomatic_complexity").GetInt32()}");
                result.AppendLine(
                    $"Complexity Warning: {selectedMethod.GetProperty("complexity_warning").GetBoolean()}");
                result.AppendLine(
                    $"Long Method Warning: {selectedMethod.GetProperty("long_method_warning").GetBoolean()}");
                // ML probability (0-1 aralığındaki olasılığı yüzde olarak göster)
                if (selectedMethod.TryGetProperty("ml_probability", out var probability) &&
                    probability.ValueKind == JsonValueKind.Number)
                {
                    result.AppendLine(
                        $"ML Probability: {probability.GetDouble():P2}");
                }

                // ML risk score (0-100 arası risk skoru)
                if (selectedMethod.TryGetProperty("ml_risk_score", out var riskScore) &&
                    riskScore.ValueKind == JsonValueKind.Number)
                {
                    result.AppendLine(
                        $"ML Risk Score: {riskScore.GetInt32()}/100");
                }

                // ML risk level ve açıklaması
                if (selectedMethod.TryGetProperty("ml_risk_level", out var riskLevel) &&
                    riskLevel.ValueKind == JsonValueKind.String)
                {
                    var level = riskLevel.GetString();

                    result.AppendLine($"ML Risk Level: {level}");

                    result.AppendLine("Risk Interpretation:");

                    if (level == "Yüksek")
                    {
                        result.AppendLine(
                            "Bu metot model tarafından yüksek riskli olarak tahmin edilmiştir. " +
                            "Kodun incelenmesi ve gerekirse iyileştirilmesi önerilir.");
                    }
                    else if (level == "Orta")
                    {
                        result.AppendLine(
                            "Bu metot model tarafından orta riskli olarak tahmin edilmiştir. " +
                            "Kodun gözden geçirilmesi önerilir.");
                    }
                    else if (level == "Düşük")
                    {
                        result.AppendLine(
                            "Bu metot model tarafından düşük riskli olarak tahmin edilmiştir. " +
                            "Bu sonuç kodun tamamen hatasız olduğunu garanti etmez.");
                    }
                }

                result.AppendLine(
                    "Note: ML Probability and ML Risk Score are different metrics. " +
                    "ML Probability is a probability value; ML Risk Score is a separate risk indicator. " +
                    "They must not be interpreted as the same measurement.");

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
            catch (InvalidOperationException)
            {
                return "Analiz sonucundaki metot alanlarının formatı geçersiz.";
            }
        }
    }
}