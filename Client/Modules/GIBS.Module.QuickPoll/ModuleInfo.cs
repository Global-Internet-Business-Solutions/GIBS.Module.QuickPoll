using Oqtane.Models;
using Oqtane.Modules;

namespace GIBS.Module.QuickPoll
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "QuickPoll",
            Description = "Quick Poll module supports both registered and anonymous users",
            Version = "11.0.0",
            ServerManagerType = "GIBS.Module.QuickPoll.Manager.QuickPollManager, GIBS.Module.QuickPoll.Server.Oqtane",
            ReleaseVersions = "1.0.0,1.0.1,10.0.2,10.2.6,11.0.0",
            Dependencies = "GIBS.Module.QuickPoll.Shared.Oqtane",
            PackageName = "GIBS.Module.QuickPoll" 
        };
    }
}
