using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Infrastructure;
using Oqtane.Repository.Databases.Interfaces;

namespace GIBS.Module.QuickPoll.Repository
{
    public class QuickPollContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Models.QuickPoll> QuickPoll { get; set; }
        public virtual DbSet<Models.PollOption> PollOption { get; set; }
        public virtual DbSet<Models.PollVote> PollVote { get; set; }

        public QuickPollContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
            // ContextBase handles multi-tenant database connections
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // QuickPoll Configuration
            builder.Entity<Models.QuickPoll>().ToTable(ActiveDatabase.RewriteName("GIBSQuickPoll"));
         //   builder.Entity<Models.QuickPoll>().HasKey(e => e.PollId);
            builder.Entity<Models.QuickPoll>()
                .HasMany(p => p.Options)
                .WithOne()
                .HasForeignKey(o => o.PollId)
                .OnDelete(DeleteBehavior.Cascade);

            // PollOption Configuration
            builder.Entity<Models.PollOption>().ToTable(ActiveDatabase.RewriteName("GIBSQuickPollOptions"));
            builder.Entity<Models.PollOption>().HasKey(e => e.OptionId);

            // PollVote Configuration
            builder.Entity<Models.PollVote>().ToTable(ActiveDatabase.RewriteName("GIBSQuickPollVote"));
            builder.Entity<Models.PollVote>().HasKey(e => e.VoteId);
        }
    }
}