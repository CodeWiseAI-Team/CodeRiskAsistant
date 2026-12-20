using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Chat
{
    public record SelectedMethodRequest(Guid AnalysisId,string FilePath,string MethodName,int StartLine);
}
