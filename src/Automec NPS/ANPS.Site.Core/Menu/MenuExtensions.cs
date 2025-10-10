using ANPS.Site.Sistema.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace ANPS.Site.Core.Menu
{
    public static class MenuExtensions
    {
        public static void AddMenu(this IServiceCollection Services)
        {

            Services.AddSingleton<IMenuProvider>(Svc =>
            {
                var Configs = Svc.GetService<IConfiguration>();
                var Log = Svc.GetService<ILogger>();
                var ContentRoot = Configs.GetValue<string>(WebHostDefaults.ContentRootKey);
                return new MenuProvider(Path.Combine(ContentRoot, "Menu.json"), Log);
            });

        }
    }
}
