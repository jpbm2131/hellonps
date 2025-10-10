using Serilog;
using Serilog.Events;

namespace ANPS.Lib.Loggers
{
    public static class SerilogExtensions
    {
        private static ILogger AddProps(this ILogger Logger, params LogProp[] Props)
        {
            if (Props.Length == 0) return Logger;

            var Ret = Logger;

            foreach (var VarItem in Props)
            {
                Ret = Logger.ForContext(VarItem.Nome, VarItem.Valor, true);
            }

            return Ret;
        }
        public static ILogger CriarContexto(this ILogger Logger, Type Contexto)
        {
            return Logger.ForContext(Serilog.Core.Constants.SourceContextPropertyName, Contexto.FullName);
        }
        public static ILogger CriarContexto(this ILogger Logger, string Contexto)
        {
            if (string.IsNullOrEmpty(Contexto)) throw new ArgumentException("O contexto não pode ser nulo ou vazio.", nameof(Contexto));
            return Logger.ForContext(Serilog.Core.Constants.SourceContextPropertyName, Contexto);
        }

        public static ILogger AddVar(this ILogger Logger, string varName, object varValue)
        {
            return Logger.AddProps(new[] { new LogProp(varName, varValue) });
        }

        public static void ToError(this ILogger Logger, Exception Ex)
        {
            Logger.Error(Ex, Ex.Message);
        }

        public static void ToError(this ILogger Logger, Exception Ex, string LogMensagem)
        {
            Logger.Error(Ex, LogMensagem);
        }

        public static void ToFatal(this ILogger Logger, Exception Exception) => Logger.Fatal(Exception, Exception.Message, LogEventLevel.Fatal);

        public static Exception ToFatalException(this ILogger Logger, Exception Exception, string Mensagem = null, params object[] PropertyValues)
        {
            if (Exception == null) throw new ArgumentNullException(nameof(Exception));

            Logger.Fatal(Exception, Mensagem ?? Exception.Message, PropertyValues);
            return Exception;
        }
        public static Exception ToErrorException(this ILogger Logger, Exception Exception, string Mensagem = null, params object[] PropertyValues)
        {
            if (Exception == null) throw new ArgumentNullException(nameof(Exception));

            Logger.Error(Exception, Mensagem ?? Exception.Message, PropertyValues);
            return Exception;
        }
    }
}
