using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using Oqtane.Modules;

namespace GIBS.Module.QuickPoll.Repository
{
    public interface IQuickPollRepository
    {
        // Poll Management
        IEnumerable<Models.QuickPoll> GetQuickPolls(int ModuleId);
        Models.QuickPoll GetQuickPoll(int QuickPollId, bool tracking = true);
        Models.QuickPoll AddQuickPoll(Models.QuickPoll QuickPoll);
        Models.QuickPoll UpdateQuickPoll(Models.QuickPoll QuickPoll);
        void DeleteQuickPoll(int QuickPollId);

        // Voting Logic
        bool HasUserVoted(int pollId, string ipAddress, int userId, string fingerprint);
        void AddVote(Models.PollVote vote);
        List<Models.PollOption> GetResults(int quickPollId);
    }

    public class QuickPollRepository : IQuickPollRepository, ITransientService
    {
        private readonly IDbContextFactory<QuickPollContext> _factory;

        public QuickPollRepository(IDbContextFactory<QuickPollContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Models.QuickPoll> GetQuickPolls(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            // Use Include to bring back the options with the poll
            return db.QuickPoll.Where(item => item.ModuleId == ModuleId)
                               .Include(p => p.Options)
                               .ToList();
        }

        public Models.QuickPoll GetQuickPoll(int QuickPollId, bool tracking = true)
        {
            using var db = _factory.CreateDbContext();
            var query = db.QuickPoll.Where(item => item.PollId == QuickPollId)
                                    .Include(p => p.Options);

            return tracking ? query.FirstOrDefault() : query.AsNoTracking().FirstOrDefault();
        }

        public void AddVote(Models.PollVote vote)
        {
            using var db = _factory.CreateDbContext();
            db.PollVote.Add(vote);
            db.SaveChanges();
        }

        public List<Models.PollOption> GetResults(int quickPollId)
        {
            using var db = _factory.CreateDbContext();
            return db.PollOption
                .Where(o => o.PollId == quickPollId)
                .Select(o => new Models.PollOption
                {
                    OptionId = o.OptionId,
                    OptionText = o.OptionText,
                    ViewOrder = o.ViewOrder,
                    // On-the-fly count to avoid database sync issues
                    VoteCount = db.PollVote.Count(v => v.OptionId == o.OptionId)
                })
                .OrderBy(o => o.ViewOrder)
                .ToList();
        }

        public Models.QuickPoll AddQuickPoll(Models.QuickPoll QuickPoll)
        {
            using var db = _factory.CreateDbContext();
            db.QuickPoll.Add(QuickPoll);
            db.SaveChanges();
            return QuickPoll;
        }

        public Models.QuickPoll UpdateQuickPoll(Models.QuickPoll QuickPoll)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(QuickPoll).State = EntityState.Modified;
            // Logic to handle updated options would go here
            db.SaveChanges();
            return QuickPoll;
        }

        public void DeleteQuickPoll(int QuickPollId)
        {
            using var db = _factory.CreateDbContext();
            var QuickPoll = db.QuickPoll.Find(QuickPollId);
            db.QuickPoll.Remove(QuickPoll);
            db.SaveChanges();
        }

        public bool HasUserVoted(int pollId, string ipAddress, int userId, string fingerprint)
        {
            using var db = _factory.CreateDbContext();

            return db.PollVote.Any(v =>
                // link vote to the poll
                db.PollOption.Any(o => o.OptionId == v.OptionId && o.PollId == pollId) &&
                (
                    // authenticated user match
                    (userId != -1 && v.UserId == userId) ||
                    // anonymous user match
                    (userId == -1 && v.IPAddress == ipAddress && v.Fingerprint == fingerprint)
                )
            );
        }
    }
}