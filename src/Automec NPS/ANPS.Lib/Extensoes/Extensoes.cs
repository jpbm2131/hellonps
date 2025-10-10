using ANPS.Lib.Loggers;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Lib.Extensoes
{
    public static class Extensoes
    {
        #region AsyncAwait
        public static void CallAsync(this Task Tarefa, ILogger Logger)
        {
            Tarefa.ContinueWith(Tsk => Logger.ToError(Tsk.Exception), TaskContinuationOptions.OnlyOnFaulted);
        }

        public static void CallAsync(this Task Tarefa, Action<Exception> ErrorCallBack)
        {
            Tarefa.ContinueWith(Tsk => ErrorCallBack(Tsk.Exception), TaskContinuationOptions.OnlyOnFaulted);
        }

        public static Task IgnoreCtx(this Task Task)
        {
            Task.ConfigureAwait(false);
            return Task;
        }


        public static Task<T> IgnoreCtx<T>(this Task<T> Task)
        {
            Task.ConfigureAwait(false);
            return Task;
        }

        #endregion
        #region Url

        public static string CombineEndPoints(this string Root, params string[] Endpoints)
        {
            if (Root == null) throw new ArgumentNullException(nameof(Root));

            if (Root.EndsWith("/")) Root = Root.InverseRemove(0);
            foreach (var EndPoint in Endpoints)
            {
                var EP = EndPoint;
                if (!EP.StartsWith("/")) EP = "/" + EP;

                Root = Root + EP;
            }

            return (Root.IsNullOrEmpty()) ? "/" : Root;

        }

        #endregion
        #region Json
        public static bool Existe(this JObject J, string Key)
        {
            if (string.IsNullOrWhiteSpace(Key)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Key));
            return J[Key] is not null;
        }
        public static bool EhBoolean(this JObject J, string Key)
        {
            if (string.IsNullOrWhiteSpace(Key)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Key));
            if (!J.Existe(Key)) return false;

            return J[Key].Type == JTokenType.Boolean;
        }

        public static bool EhNumerico(this JObject J, string Key)
        {
            if (string.IsNullOrWhiteSpace(Key)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Key));
            if (!J.Existe(Key)) return false;

            return J[Key].Type == JTokenType.Float || J[Key].Type == JTokenType.Integer;
        }
        public static bool EhData(this JObject J, string Key)
        {
            if (string.IsNullOrWhiteSpace(Key)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Key));
            if (!J.Existe(Key)) return false;

            return J[Key].Type == JTokenType.Date;
        }
        #endregion

        public static DateTime OuNow(this DateTime? Data)
        {
            if (!Data.HasValue) return DateTime.Now;
            return !Data.Value.Equals(DateTime.MinValue) ? Data.Value : DateTime.Now;
        }
    }
}
