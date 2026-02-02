using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Oqtane.Enums;
using Oqtane.Extensions;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using GIBS.Module.QuickPoll.Repository;
using System.Security.Claims;

namespace GIBS.Module.QuickPoll.Services
{
    public class ServerQuickPollService : IQuickPollService
    {
        private readonly IQuickPollRepository _QuickPollRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;

        public ServerQuickPollService(IQuickPollRepository QuickPollRepository, IUserPermissions userPermissions, ITenantManager tenantManager, ILogManager logger, IHttpContextAccessor accessor)
        {
            _QuickPollRepository = QuickPollRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
        }

        public Task<List<Models.QuickPoll>> GetQuickPollsAsync(int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_QuickPollRepository.GetQuickPolls(ModuleId).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<Models.QuickPoll> GetQuickPollAsync(int QuickPollId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_QuickPollRepository.GetQuickPoll(QuickPollId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Get Attempt {QuickPollId} {ModuleId}", QuickPollId, ModuleId);
                return null;
            }
        }

        public Task<Models.QuickPoll> AddQuickPollAsync(Models.QuickPoll QuickPoll)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, QuickPoll.ModuleId, PermissionNames.Edit))
            {
                return Task.FromResult(_QuickPollRepository.AddQuickPoll(QuickPoll));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Add Attempt {QuickPoll}", QuickPoll);
                return null;
            }
        }

        public Task<Models.QuickPoll> UpdateQuickPollAsync(Models.QuickPoll QuickPoll)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, QuickPoll.ModuleId, PermissionNames.Edit))
            {
                return Task.FromResult(_QuickPollRepository.UpdateQuickPoll(QuickPoll));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Update Attempt {QuickPoll}", QuickPoll);
                return null;
            }
        }

        public Task DeleteQuickPollAsync(int QuickPollId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.Edit))
            {
                _QuickPollRepository.DeleteQuickPoll(QuickPollId);
                return Task.CompletedTask;
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Delete Attempt {QuickPollId} {ModuleId}", QuickPollId, ModuleId);
                return Task.CompletedTask;
            }
        }

        public Task AddVoteAsync(Models.PollVote vote, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                string ip = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                int? userId = GetUserId(_accessor.HttpContext.User);

                vote.UserId = userId;
                vote.IPAddress = ip;
                vote.CreatedBy = userId?.ToString() ?? "Anonymous";

                _QuickPollRepository.AddVote(vote);
                return Task.CompletedTask;
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Vote Attempt {Vote} {ModuleId}", vote, ModuleId);
                return Task.CompletedTask;
            }
        }

        public Task<List<Models.PollOption>> GetResultsAsync(int quickPollId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_QuickPollRepository.GetResults(quickPollId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Results Attempt {QuickPollId} {ModuleId}", quickPollId, ModuleId);
                return null;
            }
        }

        public Task<bool> HasUserVotedAsync(int pollId, int moduleId, string fingerprint)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.View))
            {
                string ip = _accessor.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
                int userId = GetUserIdAsInt(_accessor.HttpContext.User);
                return Task.FromResult(_QuickPollRepository.HasUserVoted(pollId, ip, userId, fingerprint));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll HasUserVoted Attempt {PollId} {ModuleId}", pollId, moduleId);
                return Task.FromResult(true); // Block voting if not authorized to view
            }
        }

        private int? GetUserId(ClaimsPrincipal user)
        {
            if (user.Identity.IsAuthenticated)
            {
                var id = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(id, out int userId))
                {
                    return userId;
                }
            }
            return null;
        }

        private int GetUserIdAsInt(ClaimsPrincipal user) => GetUserId(user) ?? -1;
    }
}