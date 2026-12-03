using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Chat
{
    public interface IApplicationDbContext
    {
        DbSet<ChatSession> ChatSessions { get; }
        DbSet<ChatMessage> ChatMessages { get; }
        DbSet<Domain.Entities.Document> Documents { get; }
        DbSet<Domain.Entities.Project> Projects { get; }
        DbSet<Domain.Entities.Analysis> Analyses { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    }
}
