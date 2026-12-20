using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Chat
{
    public record ChatRequest
    {
        public Guid SessionId { get; set; }
        public Guid ProjectId { get; set; }
        public string Message { get; init; } = string.Empty;
        public SelectedMethodRequest? SelectedMethod { get; init; }

    }
}

