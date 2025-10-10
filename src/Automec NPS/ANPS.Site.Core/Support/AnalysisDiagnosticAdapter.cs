using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DiagnosticAdapter;
using Serilog;

namespace ANPS.Site.Core.Support
{
    public class AnalysisDiagnosticAdapter
    {
        private readonly ILogger _Logger;
        public AnalysisDiagnosticAdapter(ILogger Logger)
        {
            _Logger = Logger.ForContext<AnalysisDiagnosticAdapter>();
        }

        [DiagnosticName("Microsoft.AspNetCore.MiddlewareAnalysis.MiddlewareStarting")]
        public void OnMiddlewareStarting(HttpContext HTTPContext, string Name, Guid Instance, long Timestamp)
        {
            _Logger.Information("MiddlewareStarting: '{Name}'; Request Path: '{Path}'", Name, HTTPContext.Request.Path);
        }

        [DiagnosticName("Microsoft.AspNetCore.MiddlewareAnalysis.MiddlewareException")]
        public void OnMiddlewareException(Exception Exception, HttpContext HTTPContext, string Name, Guid Instance, long Timestamp, long Duration)
        {
            _Logger.Information("MiddlewareException: '{Nome}'; '{Mensagem}'", Name, Exception.Message);
        }

        [DiagnosticName("Microsoft.AspNetCore.MiddlewareAnalysis.MiddlewareFinished")]
        public void OnMiddlewareFinished(HttpContext HTTPContext, string Name, Guid Instance, long Timestamp, long Duration)
        {
            _Logger.Information("MiddlewareFinished: '{Nome}'; Status: '{StatusCode}'", Name, HTTPContext.Response.StatusCode);
        }
    }

}
