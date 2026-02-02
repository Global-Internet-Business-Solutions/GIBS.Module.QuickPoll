using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Oqtane.Services;
using Oqtane.Shared;
using System.Net;

namespace GIBS.Module.QuickPoll.Services
{
    public interface IQuickPollService
    {
        Task<List<Models.QuickPoll>> GetQuickPollsAsync(int ModuleId);

        Task<Models.QuickPoll> GetQuickPollAsync(int QuickPollId, int ModuleId);

        Task<Models.QuickPoll> AddQuickPollAsync(Models.QuickPoll QuickPoll);

        Task<Models.QuickPoll> UpdateQuickPollAsync(Models.QuickPoll QuickPoll);

        Task DeleteQuickPollAsync(int QuickPollId, int ModuleId);

        // Voting Logic
        Task AddVoteAsync(Models.PollVote vote, int ModuleId);

        Task<List<Models.PollOption>> GetResultsAsync(int quickPollId, int ModuleId);

        Task<bool> HasUserVotedAsync(int pollId, int moduleId, string fingerprint);
    }

    public class QuickPollService : ServiceBase, IQuickPollService
    {
        public QuickPollService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("QuickPoll");

        public async Task<List<Models.QuickPoll>> GetQuickPollsAsync(int ModuleId)
        {
            List<Models.QuickPoll> QuickPolls = await GetJsonAsync<List<Models.QuickPoll>>(CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}", EntityNames.Module, ModuleId), Enumerable.Empty<Models.QuickPoll>().ToList());
            return QuickPolls.OrderBy(item => item.Name).ToList();
        }

        public async Task<Models.QuickPoll> GetQuickPollAsync(int QuickPollId, int ModuleId)
        {
            return await GetJsonAsync<Models.QuickPoll>(CreateAuthorizationPolicyUrl($"{Apiurl}/{QuickPollId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<Models.QuickPoll> AddQuickPollAsync(Models.QuickPoll QuickPoll)
        {
            return await PostJsonAsync<Models.QuickPoll>(CreateAuthorizationPolicyUrl($"{Apiurl}", EntityNames.Module, QuickPoll.ModuleId), QuickPoll);
        }

        public async Task<Models.QuickPoll> UpdateQuickPollAsync(Models.QuickPoll QuickPoll)
        {
            return await PutJsonAsync<Models.QuickPoll>(CreateAuthorizationPolicyUrl($"{Apiurl}/{QuickPoll.PollId}", EntityNames.Module, QuickPoll.ModuleId), QuickPoll);
        }

        public async Task DeleteQuickPollAsync(int QuickPollId, int ModuleId)
        {
            await DeleteAsync(CreateAuthorizationPolicyUrl($"{Apiurl}/{QuickPollId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task AddVoteAsync(Models.PollVote vote, int ModuleId)
        {
            await PostJsonAsync(CreateAuthorizationPolicyUrl($"{Apiurl}/vote?moduleid={ModuleId}", EntityNames.Module, ModuleId), vote);
        }

        public async Task<List<Models.PollOption>> GetResultsAsync(int quickPollId, int ModuleId)
        {
            return await GetJsonAsync<List<Models.PollOption>>(CreateAuthorizationPolicyUrl($"{Apiurl}/results/{quickPollId}?moduleid={ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<bool> HasUserVotedAsync(int pollId, int moduleId, string fingerprint)
        {
            var encodedFingerprint = WebUtility.UrlEncode(fingerprint);
            return await GetJsonAsync<bool>(CreateAuthorizationPolicyUrl($"{Apiurl}/hasvoted/{pollId}/{moduleId}/{encodedFingerprint}", EntityNames.Module, moduleId));
        }
    }
}