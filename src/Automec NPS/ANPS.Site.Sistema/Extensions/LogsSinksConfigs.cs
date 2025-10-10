using Serilog.Events;

namespace ANPS.Site.Sistema.Extensions;

internal class FileLogConfigs : LogSinkConfigs
{
    public string Caminho { get; set; }
    public RolagensDeLog Rolagem { get; set; }
    public long LogSizeLimite { get; set; }

    public enum RolagensDeLog
    {
        Horaria = 0,
        Diaria = 1
    }

}


internal abstract class LogSinkConfigs
{
    public bool Desabilitado { get; set; }
    public LogEventLevel Nivel { get; set; }
}