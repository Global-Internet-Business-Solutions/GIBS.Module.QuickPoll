using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Oqtane.Services;
using GIBS.Module.QuickPoll.Services;

namespace GIBS.Module.QuickPoll.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            if (!services.Any(s => s.ServiceType == typeof(IQuickPollService)))
            {
                services.AddScoped<IQuickPollService, QuickPollService>();
            }
        }
    }
}
