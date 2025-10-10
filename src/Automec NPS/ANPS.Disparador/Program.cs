using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using ANPS.Disparador;
using ANPS.Disparador.BGServices;
using ANPS.Lib.Extensoes;
using ANPS.Sistema.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Console.OutputEncoding = Encoding.UTF8;

ANPS.Sistema.Extensions.SetupExtensions.ConfigurarLogger();

try
{
    var Builder = Host.CreateApplicationBuilder(args);

    Builder.SetConfigs("AM-NPS-DISPARADOR", Log.Logger);

    Builder.AddSerilog();

    Log.Information("Iniciando a aplicação");
    Log.Information("Versão: {Versao}", FileVersionInfo.GetVersionInfo(Assembly.GetEntryAssembly().Location).FileVersion.ToString());
    Log.Information("APP Assembly: {Nome}", Assembly.GetExecutingAssembly().GetName().Name);

    Builder.Services.AddDisparadorDataServices();
    Builder.Services.AddConfigs();


    Builder.Services.AddHostedService<DiparadorBgSvc>();

    var APP = Builder.Build();

    Log.Warning("Nível de log padrão: {DefaultLogLevel}", CurrentLoggerLevel.CurrentLevel);
    Log.Information("Aplicação Iniciada");


    APP.Run();


} catch (Exception Ex)
{

    Log.Fatal(Ex, "A aplicação terminou inesperadamente");

} finally
{

    Log.CloseAndFlush();

}

