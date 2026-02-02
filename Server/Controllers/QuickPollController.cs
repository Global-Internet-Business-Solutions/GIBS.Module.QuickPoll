using GIBS.Module.QuickPoll.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Oqtane.Controllers;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Shared;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIBS.Module.QuickPoll.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class QuickPollController : ModuleControllerBase
    {
        private readonly IQuickPollService _quickPollService;

        public QuickPollController(IQuickPollService quickPollService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _quickPollService = quickPollService;
        }

        // GET: api/<controller>?moduleid=x
        [HttpGet]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<ActionResult<IEnumerable<Models.QuickPoll>>> Get(string moduleid)
        {
            if (int.TryParse(moduleid, out int ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                return Ok(await _quickPollService.GetQuickPollsAsync(ModuleId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Get Attempt {ModuleId}", moduleid);
                return Forbid();
            }
        }

        // GET api/<controller>/5
        [HttpGet("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<ActionResult<Models.QuickPoll>> Get(int id, int moduleid)
        {
            if (IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                Models.QuickPoll quickPoll = await _quickPollService.GetQuickPollAsync(id, moduleid);
                if (quickPoll != null)
                {
                    return Ok(quickPoll);
                }
                return NotFound();
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Get Attempt {QuickPollId} {ModuleId}", id, moduleid);
                return Forbid();
            }
        }

        // POST api/<controller>
        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult<Models.QuickPoll>> Post([FromBody] Models.QuickPoll quickPoll)
        {
            if (ModelState.IsValid && IsAuthorizedEntityId(EntityNames.Module, quickPoll.ModuleId))
            {
                quickPoll = await _quickPollService.AddQuickPollAsync(quickPoll);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "QuickPoll Added {QuickPoll}", quickPoll);
                return Ok(quickPoll);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Post Attempt {QuickPoll}", quickPoll);
                return Forbid();
            }
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult<Models.QuickPoll>> Put(int id, [FromBody] Models.QuickPoll quickPoll)
        {
            if (ModelState.IsValid && quickPoll.PollId == id && IsAuthorizedEntityId(EntityNames.Module, quickPoll.ModuleId))
            {
                quickPoll = await _quickPollService.UpdateQuickPollAsync(quickPoll);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "QuickPoll Updated {QuickPoll}", quickPoll);
                return Ok(quickPoll);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Put Attempt {QuickPoll}", quickPoll);
                return Forbid();
            }
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult> Delete(int id, int moduleid)
        {
            if (IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                await _quickPollService.DeleteQuickPollAsync(id, moduleid);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "QuickPoll Deleted {QuickPollId}", id);
                return Ok();
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Delete Attempt {QuickPollId} {ModuleId}", id, moduleid);
                return Forbid();
            }
        }

        [HttpPost("vote")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<ActionResult> Vote([FromQuery] int moduleid, [FromBody] Models.PollVote vote)
        {
            if (IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                await _quickPollService.AddVoteAsync(vote, moduleid);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "QuickPoll Vote Added {Vote}", vote);
                return Ok();
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Vote Attempt {Vote} {ModuleId}", vote, moduleid);
                return Forbid();
            }
        }

        [HttpGet("results/{id}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<ActionResult<IEnumerable<Models.PollOption>>> GetResults(int id, [FromQuery] int moduleid)
        {
            if (IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                return Ok(await _quickPollService.GetResultsAsync(id, moduleid));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll Results Attempt {QuickPollId} {ModuleId}", id, moduleid);
                return Forbid();
            }
        }

        // GET api/<controller>/hasvoted/5/1/xyz
        [HttpGet("hasvoted/{id}/{moduleid}/{fingerprint}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<ActionResult<bool>> HasUserVoted(int id, int moduleid, string fingerprint)
        {
            if (IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                var hasVoted = await _quickPollService.HasUserVotedAsync(id, moduleid, fingerprint);
                return Ok(hasVoted);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized QuickPoll HasUserVoted Attempt {PollId} {ModuleId}", id, moduleid);
                return Forbid();
            }
        }
    }
}