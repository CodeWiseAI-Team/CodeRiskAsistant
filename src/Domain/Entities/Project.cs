using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Project
    {
        public Guid ProjectId { get; set; }

        public Guid UserId { get; set; }

        public string ProjectName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public AppUser User { get; set; } = null!;

        public ICollection<Analysis> Analyses { get; set; } = new List<Analysis>();
        public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
    }
}
