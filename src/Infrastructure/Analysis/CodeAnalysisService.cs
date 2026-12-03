using Application.Analysis;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace Infrastructure.Analysis
{
    public class CodeAnalysisService : ICodeAnalysisService
    {
        private readonly HttpClient _httpClient;

        public CodeAnalysisService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> AnalyzeAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            using var content = new MultipartFormDataContent();

            await using var stream = file.OpenReadStream();

            using var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue("application/zip");

            content.Add(
                fileContent,
                "files",
                file.FileName);

            var response = await _httpClient.PostAsync(
                "/api/analyze",
                content,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync(
                cancellationToken);
        }
    }
}