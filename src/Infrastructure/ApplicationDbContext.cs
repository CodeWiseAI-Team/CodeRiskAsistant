using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Chat;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure
{
    public class ApplicationDbContext : IdentityDbContext<AppUser,IdentityRole<Guid>,Guid>, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<Domain.Entities.Document> Documents => Set<Domain.Entities.Document>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Domain.Entities.Analysis> Analyses => Set<Domain.Entities.Analysis>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ChatSession>()
                .HasOne(session => session.User)
                .WithMany(user => user.Sessions)
                .HasForeignKey(session => session.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Project>()
                .HasOne(project => project.User)
                .WithMany(user => user.Projects)
                .HasForeignKey(project => project.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Domain.Entities.Analysis>()
                .HasOne(analysis => analysis.Project)
                .WithMany(project => project.Analyses)
                .HasForeignKey(analysis => analysis.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Domain.Entities.Document>()
                .HasOne(document=>document.Session)
                .WithMany(session=>session.Documents)
                .HasForeignKey(document=>document.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        
    }
}
