using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ANPS.Lib.Middlewares
{
    public class TrafficTraceMiddleware
    {
        private readonly RequestDelegate _Next;
        private readonly ILogger<TrafficTraceMiddleware> _Log;

        public TrafficTraceMiddleware(RequestDelegate Next, ILogger<TrafficTraceMiddleware> Log)
        {
            _Next = Next;
            _Log = Log;
        }

        public async Task Invoke(HttpContext Ctx)
        {
            var Sw = Stopwatch.StartNew(); // qualquer stopwatch leve
            var Corr = Ctx.TraceIdentifier ?? Guid.NewGuid().ToString("N");
            Ctx.Items["corr"] = Corr;

            _Log.LogInformation("IN  {corr} {method} {path} -> {remote}",
                Corr, Ctx.Request.Method, Ctx.Request.Path, Ctx.Connection.RemoteIpAddress);

            // snapshot antes do resto
            DumpRouteAndAuth(Ctx, "before");

            await _Next(Ctx);

            DumpRouteAndAuth(Ctx, "after");
            _Log.LogInformation("OUT {corr} {status} {ms}ms", Corr, Ctx.Response.StatusCode, Sw.ElapsedMilliseconds);
        }

        private void DumpRouteAndAuth(HttpContext Ctx, string Stage)
        {
            var Route = Ctx.GetEndpoint()?.DisplayName ?? "(no-endpoint)";
            var User = Ctx.User?.Identity?.IsAuthenticated == true ? Ctx.User.Identity.Name : "(anon)";
            _Log.LogInformation("STAGE {stage} route={route} user={user}", Stage, Route, User);
        }
    }
}
