using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Analysis
    {
        public Guid AnalysisId { get; set; }

        public Guid ProjectId { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string Status { get; set; } = "Uploaded";

        public DateTime CreatedAt { get; set; }
        public string? AnalysisResult { get; set; }

        public Project Project { get; set; } = null!;
    }
}
