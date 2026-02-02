using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Oqtane.Modules;
using Oqtane.Models;
using Oqtane.Infrastructure;
using Oqtane.Interfaces;
using Oqtane.Enums;
using Oqtane.Repository;
using GIBS.Module.QuickPoll.Repository;
using System.Threading.Tasks;

namespace GIBS.Module.QuickPoll.Manager
{
    public class QuickPollManager : MigratableModuleBase, IInstallable, IPortable, ISearchable
    {
        private readonly IQuickPollRepository _QuickPollRepository;
        private readonly IDBContextDependencies _DBContextDependencies;

        public QuickPollManager(IQuickPollRepository QuickPollRepository, IDBContextDependencies DBContextDependencies)
        {
            _QuickPollRepository = QuickPollRepository;
            _DBContextDependencies = DBContextDependencies;
        }

        public bool Install(Tenant tenant, string version)
        {
            return Migrate(new QuickPollContext(_DBContextDependencies), tenant, MigrationType.Up);
        }

        public bool Uninstall(Tenant tenant)
        {
            return Migrate(new QuickPollContext(_DBContextDependencies), tenant, MigrationType.Down);
        }

        public string ExportModule(Oqtane.Models.Module module)
        {
            string content = "";
            List<Models.QuickPoll> QuickPolls = _QuickPollRepository.GetQuickPolls(module.ModuleId).ToList();
            if (QuickPolls != null)
            {
                content = JsonSerializer.Serialize(QuickPolls);
            }
            return content;
        }

        public void ImportModule(Oqtane.Models.Module module, string content, string version)
        {
            List<Models.QuickPoll> QuickPolls = null;
            if (!string.IsNullOrEmpty(content))
            {
                QuickPolls = JsonSerializer.Deserialize<List<Models.QuickPoll>>(content);
            }
            if (QuickPolls != null)
            {
                foreach(var QuickPoll in QuickPolls)
                {
                    _QuickPollRepository.AddQuickPoll(new Models.QuickPoll { ModuleId = module.ModuleId, Name = QuickPoll.Name });
                }
            }
        }

        public Task<List<SearchContent>> GetSearchContentsAsync(PageModule pageModule, DateTime lastIndexedOn)
        {
           var searchContentList = new List<SearchContent>();

           foreach (var QuickPoll in _QuickPollRepository.GetQuickPolls(pageModule.ModuleId))
           {
               if (QuickPoll.ModifiedOn >= lastIndexedOn)
               {
                   searchContentList.Add(new SearchContent
                   {
                       EntityName = "GIBSQuickPoll",
                       EntityId = QuickPoll.PollId.ToString(),
                       Title = QuickPoll.Name,
                       Body = QuickPoll.Name,
                       ContentModifiedBy = QuickPoll.ModifiedBy,
                       ContentModifiedOn = QuickPoll.ModifiedOn
                   });
               }
           }

           return Task.FromResult(searchContentList);
        }
    }
}
