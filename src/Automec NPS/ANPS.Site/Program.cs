
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using ANPS.Lib.Extensoes;
using ANPS.Site.Core.Extensions;
using ANPS.Site.Core.Handlers;
using ANPS.Site.Core.Menu;
using ANPS.Site.Sistema.Extensions;
using Pnukee.Auth;
using Serilog;
using SYSExt = ANPS.Site.Sistema.Extensions;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Console.OutputEncoding = Encoding.UTF8;

SYSExt.SetupExtensions.ConfigurarLogger();

try
{
    var Builder = WebApplication.CreateBuilder(args);

    Builder.SetConfigs("AM-NPS-SITE", Log.Logger);

    Builder.AddSerilog();

    Log.Information("Iniciando a aplicação");
    Log.Information("Versão: {Versao}", FileVersionInfo.GetVersionInfo(Assembly.GetEntryAssembly().Location).FileVersion.ToString());
    Log.Information("APP Assembly: {Nome}", Assembly.GetExecutingAssembly().GetName().Name);

    Builder.Services.AddMenu();
    Builder.Services.AddHttpContextAccessor();
    Builder.Services.AddSistema();
    Builder.Services.AddAntiforgery(X => X.HeaderName = "X-CSRF-TOKEN");

    Builder.AddRazorPages();
    Builder.Services.AddAppControllers();
    Builder.Services.AddProblemDetails();
    Builder.Services.UseBundles();


    Builder.AddTokenAuth();


    var APP = Builder.Build();

    APP.UseRequestLogResumo();
    APP.UseExceptionHandler();
    APP.ConfigurarCultura();

    APP.UseAntiforgery();

    APP.MapAssets();
    //APP.AddErrorStrategy();

    if (APP.Configuration.GetValue("ForceHttps", true))
    {
        APP.UseHsts();
        APP.UseHttpsRedirection();
    }

    APP.UseAssets();
    APP.UseRouting();

    APP.UseAuthentication();
    APP.UseLogin("/login");
    APP.UseCustomAuthorization();
    APP.UseSeletorDeCliente();

    APP.MapRazorPages();
    APP.MapControllers();

    APP.AddErrorStrategy();


    Log.Warning("Nível de log padrão: {DefaultLogLevel}", CurrentLoggerLevel.CurrentLevel);
    Log.Information("Aplicação Iniciada");

    APP.MapGet("/assets/scripts/virtual/frontconfigs.js", FrontConfigsCreator.CriarFrontConfigs);
    APP.MapGet("/assets/scripts/virtual/tokenservice.js", new TokenServiceJSHandler().Execute);

    APP.Run();


} catch (Exception Ex)
{

    Log.Fatal(Ex, "A aplicação terminou inesperadamente");

} finally
{

    Log.CloseAndFlush();

}

