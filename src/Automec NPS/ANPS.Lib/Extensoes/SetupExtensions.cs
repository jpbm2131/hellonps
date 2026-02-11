using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ANPS.Lib.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.AspNetCore;
using Serilog.Events;

namespace ANPS.Lib.Extensoes;

public static class SetupExtensions
{
    public static void UseRequestLogResumo(this IApplicationBuilder App)
    {
        App.UseSerilogRequestLogging((X) => ConfigureRequestLogging(X, App.ApplicationServices.GetRequiredService<IConfiguration>().GetValue("PaginaLentaThreshold", 1000)));
    }

    private static void ConfigureRequestLogging(RequestLoggingOptions Options, int PaginaLentaThreshoud)
    {
        if (PaginaLentaThreshoud <= 0) PaginaLentaThreshoud = 1000;

        var TemplateTag = "";
        var Template = "{TAG}HTTP {RequestMethod} {RequestPath} respondeu {StatusCode} em {Elapsed:0.0000} ms";


        Options.GetLevel = (HTTPContext, elapsed, ex) =>
        {
            if (ex is not null || HTTPContext.Response.StatusCode > 399)
            {
                TemplateTag = "[ERROR] ";
                return LogEventLevel.Error;
            }

            if (elapsed > PaginaLentaThreshoud)
            {
                TemplateTag = "[SLOW] ";
                return LogEventLevel.Warning;
            }

            TemplateTag = "[OK] ";
            return LogEventLevel.Verbose;
        };

        Options.GetMessageTemplateProperties = (HttpContext, Path, elapsed, status) =>
        {
            return new[]
            {
                new LogEventProperty("TAG", new ScalarValue(TemplateTag)),
                new LogEventProperty("RequestMethod", new ScalarValue(HttpContext.Request.Method)),
                new LogEventProperty("RequestPath", new ScalarValue(Path)),
                new LogEventProperty("StatusCode", new ScalarValue(status)),
                new LogEventProperty("Elapsed", new ScalarValue(elapsed)),
            };
        };

        Options.MessageTemplate = Template;
    }
    public static void ConfigurarCultura(this IApplicationBuilder App)
    {

        Log.Information("Configurando a Cultura da Aplicação");

        var Culture = new CultureInfo("pt-BR");

        CultureInfo.DefaultThreadCurrentCulture = Culture;
        CultureInfo.DefaultThreadCurrentUICulture = Culture;

        Thread.CurrentThread.CurrentCulture = Culture;
        Thread.CurrentThread.CurrentUICulture = Culture;

        App.UseRequestLocalization(new RequestLocalizationOptions()
        {
            DefaultRequestCulture = new RequestCulture(new CultureInfo("pt-BR")),
            SupportedCultures = new List<CultureInfo>
            {
                new("pt-BR")
            },
            SupportedUICultures = new List<CultureInfo>
            {
                new("pt-BR")
            },
        });

    }
    public static void AddAppControllers(this IServiceCollection Services)
    {

        Services.AddControllers((Options) =>
            {
                Options.Filters.Add<ControllerFinalizatorFilter>();

            })
            .AddJsonOptions(Options =>
            {
                Options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

            }).AddNewtonsoftJson();

    }
    public static void SetConfigs(this IHostApplicationBuilder Builder, string SettingsPrefix, ILogger Logger)
    {
        return;
#if !DEBUG
        const string APP_SETTINGS_PATH = "appsettings.json";
        var TempAPPSettingsPath = Path.Combine("Configs", SettingsPrefix + "-appsettings.json");

        if (!File.Exists(TempAPPSettingsPath))
        {
            var JsonText = File.ReadAllText(APP_SETTINGS_PATH);

            var Root = JsonNode.Parse(RemoverComentariosJson(JsonText))?.AsObject() ?? new JsonObject();

            SubistituirComEnv(SettingsPrefix, Root, Logger);

            File.WriteAllText(TempAPPSettingsPath, Root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        }
        Builder.Configuration
            .AddJsonFile(TempAPPSettingsPath, optional: false)
            .AddEnvironmentVariables(); //FallBack

#endif 

    }
    private static string RemoverComentariosJson(string Json)
    {
        Json = Regex.Replace(Json, @"/\*.*?\*/", "", RegexOptions.Singleline);
        Json = Regex.Replace(Json, @"(?<!:)//.*?$", "", RegexOptions.Multiline);

        return Json;
    }

    private static void SubistituirComEnv(string SettingsPrefix, JsonNode Node, ILogger Logger, string ParentKey = "", JsonNode Parent = null, string KeyOuIndex = null)
    {

        if (Node is JsonObject Obj)
        {
            foreach (var Kvp in Obj.ToList())
            {
                var FullKey = string.IsNullOrEmpty(ParentKey) ? Kvp.Key : $"{ParentKey}__{Kvp.Key}";
                SubistituirComEnv(SettingsPrefix, Kvp.Value, Logger, FullKey, Obj, Kvp.Key);
            }
        }
        else if (Node is JsonArray JArray)
        {
            for (var i = 0; i < JArray.Count; i++)
            {
                var FullKey = $"{ParentKey}__{i}";
                SubistituirComEnv(SettingsPrefix, JArray[i], Logger, FullKey, JArray, i.ToString());
            }
        }
        else
        {
            // Prioridade: {ServicePrefix}__Key > Key
            var EnvKeyService = $"{SettingsPrefix}__{ParentKey}";

            var EnvValue = Environment.GetEnvironmentVariable(EnvKeyService)
                           ?? Environment.GetEnvironmentVariable(ParentKey);

            if (EnvValue == null) return;

            Logger?.Debug("Substituindo config key {Key} com valor .env {Value}", EnvKeyService, EnvValue);


            if (Parent is JsonObject ObjParent && KeyOuIndex != null)
            {
                ObjParent[KeyOuIndex] = EnvValue;
            }
            else if (Parent is JsonArray JArrayParent && int.TryParse(KeyOuIndex, out var Idx))
            {
                JArrayParent[Idx] = InferTipoJson(EnvValue);
            }
        }

    }
    private static JsonNode InferTipoJson(string Value)
    {
        if (bool.TryParse(Value, out var B)) return JsonValue.Create(B);
        if (int.TryParse(Value, out var I)) return JsonValue.Create(I);
        if (double.TryParse(Value, out var D)) return JsonValue.Create(D);
        return JsonValue.Create(Value);
    }
}