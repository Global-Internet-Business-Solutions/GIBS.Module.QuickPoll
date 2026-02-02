using Microsoft.AspNetCore.Builder; 
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;
using GIBS.Module.QuickPoll.Repository;
using GIBS.Module.QuickPoll.Services;

namespace GIBS.Module.QuickPoll.Startup
{
    public class ServerStartup : IServerStartup
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // not implemented
        }

        public void ConfigureMvc(IMvcBuilder mvcBuilder)
        {
            // not implemented
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IQuickPollService, ServerQuickPollService>();
            services.AddDbContextFactory<QuickPollContext>(opt => { }, ServiceLifetime.Transient);
        }
    }
}
