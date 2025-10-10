using ANPS.Site.Sistema.Extensions;
using Microsoft.Extensions.Configuration;
using Serilog.Events;

namespace ANPS.Site.Sistema.Loggers;

internal class LoggerConfigs
{

    public LoggerConfigs(IConfigurationSection LogginConfigsSection)
    {
        if (LogginConfigsSection is not null || LogginConfigsSection.Value is not null)
        {
            LogginConfigsSection.Bind(this);
            this.ExtrairOverrides(LogginConfigsSection);
        }

    }

    private void ExtrairOverrides(IConfigurationSection LogginConfigsSection)
    {

        var OverridesDic = ConvertToDictionary(LogginConfigsSection.GetSection("LogLevel"));

        var Buffer = new List<LogLevelConfig>();

        foreach (string Key in OverridesDic.Keys)
        {
            var Value = OverridesDic[Key];
            if (Value.Equals("Trace", StringComparison.OrdinalIgnoreCase)) { Value = "Verbose"; }
            if (Value.Equals("Critical", StringComparison.OrdinalIgnoreCase)) { Value = "Fatal"; }
            if (Value.Equals("None", StringComparison.OrdinalIgnoreCase)) { Value = "Fatal"; }

            if (Enum.TryParse<LogEventLevel>(Value, true, out var LevelResult))
            {
                Buffer.Add(new LogLevelConfig()
                {
                    Source = Key.Split(":").Last(),
                    EventLevel = LevelResult
                });
            }
            ;

        }

        this.LogLevels = Buffer.ToArray();

    }

    private Dictionary<string, string> ConvertToDictionary(IConfigurationSection Config, Dictionary<string, string> Dados = null, IConfigurationSection Top = null)
    {
        Dados ??= new Dictionary<string, string>();
        var Children = Config.GetChildren();
        foreach (var Child in Children)
        {
            if (Child.Value == null)
            {
                ConvertToDictionary(Config.GetSection(Child.Key), Dados);
                continue;
            }

            var Key = Top != null ? Child.Path.Substring(Top.Path.Length + 1) : Child.Path;
            Dados[Key] = Child.Value;
        }

        return Dados;
    }

    public FileLogConfigs File { get; set; }

    public LogLevelConfig[] LogLevels { get; set; }

}

public class LogLevelConfig
{
    public string Source { get; set; }
    public LogEventLevel EventLevel { get; set; }
}
