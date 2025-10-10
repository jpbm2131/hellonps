using ANPS.Site.Sistema.Sessao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Pnukee.Auth;

namespace ANPS.Site.Core.Middlewares
{
    public class SeletorClienteMiddleware
    {

        private readonly RequestDelegate _Next;
        private readonly string _SelClienteEndPoint;

        public SeletorClienteMiddleware(RequestDelegate Next, string SelClienteEndPoint)
        {
            if (string.IsNullOrWhiteSpace(SelClienteEndPoint)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(SelClienteEndPoint));
            _Next = Next;
            _SelClienteEndPoint = SelClienteEndPoint;
        }
        public Task InvokeAsync(HttpContext Context)
        {

            var EndPoint = Context.GetEndpoint();
            if (EndPoint is null) return _Next(Context);



            var AuthorizeData = EndPoint.Metadata.GetMetadata<IAuthorizeData>();
            if (AuthorizeData is null) return _Next(Context);


            var AllowAnonymous = EndPoint.Metadata.GetMetadata<IAllowAnonymous>();
            if (AllowAnonymous is not null) _Next(Context);


            if (!Context.User.Identity?.IsAuthenticated ?? false) _Next(Context);

            if (!Context.Items.TryGetValue(AuthConstants.CTX_ITEM_SESSAO, out var SessaoItem)) _Next(Context);

            var Sessao = SessaoItem as Sessao;
            if (Sessao is null) return _Next(Context);


            if (Sessao.Cliente is null)
            {
                if (!Context.Request.Path.Equals(_SelClienteEndPoint, StringComparison.OrdinalIgnoreCase))
                {
                    Context.Response.Redirect(_SelClienteEndPoint);
                    return Task.CompletedTask;
                }
            }

            return _Next(Context);
        }

    }

}
