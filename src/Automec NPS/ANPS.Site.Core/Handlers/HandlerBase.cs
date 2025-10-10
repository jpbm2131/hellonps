using ANPS.Lib.Loggers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Serilog;

namespace ANPS.Site.Core.Handlers;


public abstract class HandlerBase
{
    [AllowAnonymous]
    public async Task Execute(HttpContext Context)
    {
        this.Log = ((ILogger)Context.RequestServices.GetService(typeof(ILogger))).CriarContexto("[HANDLER] " + this.GetType().Name.Replace("handler", ""));
        this.Sistema = (Sistema.Sistema)Context.RequestServices.GetService(typeof(Sistema.Sistema));

        this.Context = Context;
        this.Request = Context.Request;
        this.Response = Context.Response;

        try
        {
            await ProcessarRequisicao();
        } catch (Exception Ex)
        {
            Log.Error(Ex, "Ocorreu um erro executando o handler");
            Context.Response.Redirect("/erro", false, false);
        }

    }

    protected HttpResponse Response { get; set; }


    protected Sistema.Sistema Sistema { get; private set; }

    protected ILogger Log { get; private set; }


    protected HttpContext Context { get; set; }

    protected HttpRequest Request { get; private set; }
    protected abstract Task ProcessarRequisicao();

    protected void Redirect(string Url)
    {
        Context.Response.Redirect(Url, false, false);
    }
}