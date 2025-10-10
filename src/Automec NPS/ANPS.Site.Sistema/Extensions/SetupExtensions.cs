using ANPS.Lib.Loggers;
using ANPS.Lib.Middlewares;
using ANPS.Site.Sistema.Loggers;
using ANPS.Site.Sistema.Sessao;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pnukee.Auth;
using Pnukee.Framework.Net;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Filters;
using Serilog.Templates;
using Serilog.Templates.Themes;

namespace ANPS.Site.Sistema.Extensions
{
    public static class CurrentLoggerLevel
    {
        public static LogEventLevel CurrentLevel { get; internal set; } = LogEventLevel.Information;
    }

    public static class SetupExtensions
    {
        private static int _LentidaoThreshould;

        public static void ConfigurarLogger()
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Async(W =>
                {
                    W.Console();
                })
                .CreateBootstrapLogger();

        }

        public static void AddSerilog(this IHostApplicationBuilder Builder, LogEventLevel ConsoleEventLevel = LogEventLevel.Debug)
        {


            Builder.Services.AddSerilog((Svc, LoggerCfgs) =>
            {
                var Configs = new LoggerConfigs(Builder.Configuration.GetSection("Logging"));

                LoggerCfgs
                    .ReadFrom.Configuration(Builder.Configuration)
                    .ReadFrom.Services(Svc)
                    .Enrich.FromLogContext()
                    .Enrich.WithExceptionDetails()
                    .Enrich.FromGlobalLogContext()
                    .Enrich.With(new ReplaceContextosEnricher())
                    .WriteTo.Async(W =>
                    {

                        W.Console(
                            new ExpressionTemplate("[{@t:HH:mm:ss} {@l:u3}] {@m}\n{Inspect(@x).Message}", theme: TemplateTheme.Literate),
                            ConsoleEventLevel
                        );

                        if (!Configs.File.Desabilitado && !Configs.File.Caminho.IsNullOrEmpty())
                        {
                            W.File(
                                new Serilog.Formatting.Json.JsonFormatter(),
                                Configs.File.Caminho,
                                rollingInterval: Configs.File.Rolagem == FileLogConfigs.RolagensDeLog.Diaria ? RollingInterval.Day : RollingInterval.Hour,
                                rollOnFileSizeLimit: Configs.File.LogSizeLimite > 0,
                                fileSizeLimitBytes: Configs.File.LogSizeLimite,

                                restrictedToMinimumLevel: Configs.File.Nivel);
                        }

                    })
                    .Filter.ByExcluding(Matching.FromSource("Microsoft.AspNetCore.StaticFiles"))
                    .Filter.ByExcluding(AplicarExclusoesDeCtx);


                if (Configs.LogLevels.SafeCount() > 0)
                {
                    Configs.LogLevels.Where(X => !X.Source.Equals("Default")).ForIn(X =>
                    {
                        LoggerCfgs.MinimumLevel.Override(X.Source, X.EventLevel);
                    });
                }

                var DefaultLog = Configs.LogLevels.FirstOrDefault(X => X.Source.Equals("Default"));
                if (DefaultLog is not null) CurrentLoggerLevel.CurrentLevel = DefaultLog.EventLevel;

                LoggerCfgs.MinimumLevel.Is(CurrentLoggerLevel.CurrentLevel);

            });


        }

        private static bool AplicarExclusoesDeCtx(LogEvent LogEvent)
        {
            var SourceCtx = string.Empty;
            var LogEx = LogEvent.Exception;
            var Ret = false;

            if (LogEvent.Properties.TryGetValue("SourceContext", out LogEventPropertyValue Property)) SourceCtx = Property.ToString();

            if (LogEx is not null)
            {
                Ret = SourceCtx.EndsWith("DeveloperExceptionPageMiddleware\"")
                      && LogEvent.Exception.Message.StartsWith("No authenticationScheme was specified");
            }

            Ret = Ret || SourceCtx.Equals("\"Pnukee.Auth.Handlers.AuthHandler\"")
                && LogEvent.MessageTemplate.Text.Equals("AuthenticationScheme: {AuthenticationScheme} was successfully authenticated.");


            return Ret;
        }


        public static void LiberarCors(this WebApplication APP)
        {
            if (!APP.Configuration.GetValue<string>("Cors").IsNullOrEmpty())
            {
                var Cors = APP.Configuration.GetValue<string>("Cors");
                var Log = APP.Services.GetService<ILogger>();

                Log.CriarContexto("Aplicação").AddVar("Cors", Cors).Warning("Liberando CORS para os domínios");
                APP.UseMiddleware<NoCorsMiddleware>(Cors);
            }
        }
        public static void UseRequestLogging(this IApplicationBuilder App)
        {
            App.UseSerilogRequestLogging(Opts =>
            {
                const string REQUEST_LOGGING_ITEM = "REQUEST_LOGGING_ITEM";
                const string REQUEST_LOGGING_ELAPSED = "REQUEST_LOGGING_ELAPSED";

                //A funcão GetLevel é chamada inicialmente no Middleware,
                //O que possibilita definir o template base no contexto
                Opts.GetLevel = (HTTPContext, Elapsed, Ex) =>
                {
                    HTTPContext.Items[REQUEST_LOGGING_ELAPSED] = Elapsed;

                    if (Ex is not null)
                    {
                        HTTPContext.Items[REQUEST_LOGGING_ITEM] = $"Response Exception => {ObterRequestPath(HTTPContext, Opts.IncludeQueryInRequestPath)} em {Elapsed}ms";
                        return LogEventLevel.Fatal;
                    }

                    if (HTTPContext.Response.StatusCode > 399)
                    {
                        HTTPContext.Items[REQUEST_LOGGING_ITEM] = $"Response Erro {HTTPContext.Response.StatusCode} => {ObterRequestPath(HTTPContext, Opts.IncludeQueryInRequestPath)} em {Elapsed}ms";
                        return LogEventLevel.Error;
                    }


                    if (_LentidaoThreshould == 0)
                    {
                        var Cfgs = App.ApplicationServices.GetService<IConfiguration>();
                        _LentidaoThreshould = Cfgs.GetValue("LentidaoThreshold", 1000);
                    }

                    if (Elapsed > _LentidaoThreshould)
                    {
                        HTTPContext.Items[REQUEST_LOGGING_ITEM] = $"Response Ok [Lento {Elapsed}ms] => {ObterRequestPath(HTTPContext, Opts.IncludeQueryInRequestPath)}";
                        return LogEventLevel.Warning;
                    }

                    HTTPContext.Items[REQUEST_LOGGING_ITEM] = $"Response Ok => {ObterRequestPath(HTTPContext, Opts.IncludeQueryInRequestPath)}";
                    return LogEventLevel.Debug;
                };

                //Aqui setamos a propriedade que servirá de template
                Opts.GetMessageTemplateProperties = (HTTPContext, _, _, _) =>
                {

                    return new LogEventProperty[] { new("Template", new ScalarValue(HTTPContext.Items[REQUEST_LOGGING_ITEM])) };

                };


                Opts.MessageTemplate = "{Template}";

                Opts.EnrichDiagnosticContext = (DiagnosticContext, HTTPContext) =>
                {
                    DiagnosticContext.Set("RequestHost", HTTPContext.Request.Host.Value);
                    DiagnosticContext.Set("Elapsed", HTTPContext.Items[REQUEST_LOGGING_ELAPSED]);
                };
            });
        }
        public static void AddTokenAuth(this IHostApplicationBuilder Builder)
        {
            var AuthSec = Builder.Configuration.GetSection("Auth");
            if (!AuthSec.Exists()) throw new InvalidOperationException("A sessão de configs Auth não existe");
            if (AuthSec.GetValue<string>("CookieNome").IsNullOrEmpty()) throw new InvalidOperationException("O nome do cookie de sessão não foi especificado na configuração CookieNome da seção Auth das configurações");

            Builder.Services.AddSingleton<SessoesCache>();
            Builder.Services.AddScoped<IAuthContextExtensor, AuthContextExtensor>();

            Builder.Services.AddTokenAuth((Opts) =>
             {
                 //Somente para a geração do certificado
                 //Opts.InstrucoesCertGen = new InstrucoesCertGen("ANPS", "C:\\temp\\ANPS-BD-PK-DEV.crt", Log.Logger);
                 Opts.ModoDeAutenticacao = Pnukee.Auth.Handlers.ModosDeObtencaoDoToken.COOKIE;
                 Opts.NomeCookieDeSessao = AuthSec.GetValue<string>("CookieNome");
                 Opts.AuthScheme = "AM-NPS-TOKEN";
                 Opts.TokenCryptoKey = AuthSec.GetValue<string>("CryptoKey");
                 Opts.SysNome = "ANPS";

             });


        }


        private static string ObterRequestPath(HttpContext HTTPContext, bool IncludeQueryInRequestPath)
        {
            var Path = IncludeQueryInRequestPath ? HTTPContext.Features.Get<IHttpRequestFeature>()?.RawTarget : HTTPContext.Features.Get<IHttpRequestFeature>()?.Path;
            if (string.IsNullOrEmpty(Path)) Path = HTTPContext.Request.Path.ToString();
            return Path;
        }
    }

}
