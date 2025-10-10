using ANPS.Lib.Loggers;
using ANPS.Site.Core.Bundlers;
using ANPS.Site.Core.Middlewares;
using ANPS.Site.Sistema.Configs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Pnukee.Framework.Net;
using SD.Lib.Bundlers;
using Serilog;

namespace ANPS.Site.Core.Extensions;

public static class SetupExtensions
{
    public static void AddRazorPages(this IHostApplicationBuilder Builder)
    {
        var RazorBuilder = Builder.Services.AddRazorPages(Options =>
        {
            Options.RootDirectory = "/";
            Options.Conventions.AddFolderRouteModelConvention("/", Model =>
            {
                var SelectorCount = Model.Selectors.Count;

                for (var I = 0; I < SelectorCount; I++)
                {
                    var Selector = Model.Selectors[I];

                    Model.Selectors.Add(new SelectorModel
                    {
                        AttributeRouteModel = new AttributeRouteModel
                        {
                            Order = 2,
                            Template = Selector.AttributeRouteModel.Template[5..]
                        }
                    });
                }
            });

        });

        if (Builder.Environment.IsDevelopment())
        {
            RazorBuilder.AddRazorRuntimeCompilation();
        }

        Builder.Services.Configure<RazorViewEngineOptions>(Opts =>
        {
            Opts.PageViewLocationFormats.Add("/Pages/Partials/{0}" + RazorViewEngine.ViewExtension);
        });


    }



    /// <summary>
    /// Configura o uso de bundlers na a aplicação
    /// </summary>
    public static void UseBundles(this IServiceCollection Services)
    {
        Services.AddSingleton((Bld) =>
        {
            var Log = Bld.GetRequiredService<Serilog.ILogger>();
            var Configs = Bld.GetRequiredService<Configs>();

            var Configurations = Bld.GetRequiredService<IConfiguration>();
            var ContentRoot = Configurations.GetValue<string>(WebHostDefaults.ContentRootKey);

            var BundleConfigs = new BundleConfigs();
            Configurations.GetSection("Bundles").Bind(BundleConfigs);

            if (BundleConfigs.CDNUrlBase.IsNullOrEmpty())
            {
                BundleConfigs.CDNUrlBase = "/";
                Log.Warning("CDN não especificado para os Bundles. Utilizando raiz do site atual");
            }

            return new BundleTable(
                Log,
                ContentRoot,
                BundleConfigs.CDNUrlBase,
                BundleConfigs.UsarBundle,
                BundleConfigs.Versionar,
                BundleConfigs.VersaoEstatica,
                BundleConfigs.UseMin);
        });

    }



    public static void MapAssets(this WebApplication App)
    {
        if (string.IsNullOrWhiteSpace(App.Environment.WebRootPath))
        {
            App.Environment.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "assets");
        }

        Log.Logger.AddVar("Diretório", App.Environment.WebRootPath).Debug("Diretório Assets mapeado");
    }
    public static IApplicationBuilder AddErrorStrategy(this WebApplication App)
    {
        return (!App.Environment.IsDevelopment()) ? App.UseExceptionHandler("/Error") : App.UseDeveloperExceptionPage();
    }

    public static IApplicationBuilder UseAssets(this WebApplication App)
    {
        return App.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
                Path.Combine(App.Environment.ContentRootPath, "assets")),
            RequestPath = "/assets"
        });
    }

    public static void UseSeletorDeCliente(this IApplicationBuilder App)
    {
        App.UseMiddleware<SeletorClienteMiddleware>("/auth/escoposel");
    }
}