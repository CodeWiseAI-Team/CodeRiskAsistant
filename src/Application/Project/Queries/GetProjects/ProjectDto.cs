using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Project.Queries.GetProjects
{
    public record ProjectDto( Guid ProjectId, string ProjectName, DateTime CreatedAt );
}
