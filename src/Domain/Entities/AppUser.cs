using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AppUser: IdentityUser<Guid>
    {
        public ICollection<ChatSession> Sessions { get; set; } = new List<ChatSession>();
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
