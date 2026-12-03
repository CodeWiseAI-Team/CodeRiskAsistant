using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Analysis
{
    public interface ICodeAnalysisService
    {
        Task<string> AnalyzeAsync(IFormFile file,CancellationToken cancellationToken);
    }
}
