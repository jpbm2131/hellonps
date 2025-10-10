using Serilog.Core;
using Serilog.Events;

namespace ANPS.Sistema.Loggers;

internal class ReplaceContextosEnricher : ILogEventEnricher
{
    #region Implementation of ILogEventEnricher

    public void Enrich(LogEvent LogEvent, ILogEventPropertyFactory PropertyFactory)
    {
        if (!LogEvent.Properties.TryGetValue(Serilog.Core.Constants.SourceContextPropertyName, out var Ctx)) return;

        if (Ctx is ScalarValue
            {
                Value: "Serilog.AspNetCore.RequestLoggingMiddleware"
            })
        {
            LogEvent.AddOrUpdateProperty(new LogEventProperty(Serilog.Core.Constants.SourceContextPropertyName, new ScalarValue("Requisição Info")));
        }

        if (Ctx is ScalarValue
            {
                Value: "Grpc.AspNetCore.Server.ServerCallHandler"
            })
        {
            LogEvent.AddOrUpdateProperty(new LogEventProperty(Serilog.Core.Constants.SourceContextPropertyName, new ScalarValue("Mecanismo GRPC")));
        }


    }

    #endregion
}