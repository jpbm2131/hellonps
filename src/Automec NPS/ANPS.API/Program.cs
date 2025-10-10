
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using ANPS.API;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Lib.Middlewares;
using ANPS.Sistema.Extensions;
using Pnukee.Auth;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Console.OutputEncoding = Encoding.UTF8;

ANPS.Sistema.Extensions.SetupExtensions.ConfigurarLogger();

try
{
    var Builder = WebApplication.CreateBuilder(args);
    Builder.SetConfigs("AM-NPS-API", Log.Logger);
    Builder.AddSerilog();

    Log.Information("Iniciando a aplicação");
    Log.Information("Versão: {Versao}", FileVersionInfo.GetVersionInfo(Assembly.GetEntryAssembly().Location).FileVersion.ToString());
    Log.Information("APP Assembly: {Nome}", Assembly.GetExecutingAssembly().GetName().Name);

    Builder.AddTokenAuth();

    Builder.Services.AddHttpContextAccessor();
    Builder.Services.AddSistema();
    Builder.Services.AddEndpointsApiExplorer();
    Builder.Services.AddProblemDetails();
    Builder.Services.AddAppControllers();
    Builder.Services.AddSwagger();


    var APP = Builder.Build();

    APP.UseRequestLogResumo();

    if (!string.IsNullOrEmpty(APP.Configuration.GetValue<string>("Cors")))
    {
        var Cors = APP.Configuration.GetValue<string>("Cors");
        Log.Logger.AddVar("Cors", Cors).Warning("Liberando CORS para os domínios");
        APP.UseMiddleware<NoCorsMiddleware>(Cors);
    }

    APP.UseRouting();
    APP.MapControllers();
    APP.LiberarCors();

    APP.UseAuthentication();
    APP.UseCustomAuthorization();

    APP.ConfigSwagger();

    if (Builder.Configuration.GetValue<bool>("Debug:TempoResposta")) APP.UseRequestLogging();

    APP.MapGet($"/{Constants.SWAGGER_TECH_ENDPOINT}", [SwaggerIgnore()] (HttpContext Http) =>
    {
        Log.Warning("Solicitada o swagger no modo Técnico");
        Http.Response.Cookies.Append(ANPS.Lib.Constants.SWAGGER_TECH_COOKIE, "true", new CookieOptions()
        {
            HttpOnly = true
        });

        Http.Response.Redirect($"/{ANPS.Lib.Constants.SWAGGER_ENDPOINT}");

    });

    APP.Run();

} catch (Exception Ex)
{
    Log.Fatal(Ex, "A aplicação terminou inesperadamente");

} finally
{
    Log.CloseAndFlush();
}

