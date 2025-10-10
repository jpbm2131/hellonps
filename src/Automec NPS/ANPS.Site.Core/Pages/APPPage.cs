using System.Text;
using System.Text.RegularExpressions;
using ANPS.Lib.Loggers;
using ANPS.Site.Core.WebControls;
using ANPS.Site.Sistema.Rest;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Pnukee.Framework.Net;
using SD.BackOffice.Code.Gerais;
using Serilog;

namespace ANPS.Site.Core.Pages
{
    public abstract class APPPage : PageModel
    {
        private string _Titulo;

        protected APPPage(Sistema.Sistema Sistema)
        {
            this.Sistema = Sistema;
            this.API = Sistema.API;

            this.Log = Sistema.Logger.CriarContexto("Pages." + this.GetType().Name.Replace("Page", "").Replace("Model", ""));
        }

        protected ILogger Log { get; private set; }

        protected Sistema.Sistema Sistema { get; }
        protected APIService API { get; set; }
        public LiteralWebControl JSInitScript { get; set; }
        public LiteralWebControl JSPreScripts { get; private set; }
        public LiteralWebControl JSScripts { get; private set; }
        private void DefinirScripts()
        {
            if (!BlocosDeScripts.Any()) return;

            var TemInit = false;
            var TemPos = false;
            var TemPre = false;


            var SB = new StringBuilder();
            var SBPre = new StringBuilder();
            var SBInit = new StringBuilder();

            SBInit.Append("<script>");
            foreach (KeyValuePair<string, BlocoDeScript> BlocoDeScript in BlocosDeScripts)
            {
                if (!BlocoDeScript.Value.InitScript) continue;

                var Bloco = BlocoDeScript.Value.Script.Trim();
                SBInit.Append(Bloco);
                if (!BlocoDeScript.Value.Script.EndsWith(";")) SBInit.Append(";");
                SBInit.AppendLine();
                TemInit = true;
            }
            SBInit.Append("</script>");


            SBPre.Append("<script>");
            foreach (KeyValuePair<string, BlocoDeScript> BlocoDeScript in BlocosDeScripts)
            {
                if (BlocoDeScript.Value.InitScript) continue;
                if (!BlocoDeScript.Value.PreScript) continue;

                var Bloco = BlocoDeScript.Value.Script.Trim();
                SBPre.Append(Bloco);
                if (!BlocoDeScript.Value.Script.EndsWith(";")) SBPre.Append(";");
                SBPre.AppendLine();
                TemPre = true;
            }
            SBPre.Append("</script>");

            SB.Append("<script>");
            foreach (KeyValuePair<string, BlocoDeScript> BlocoDeScript in BlocosDeScripts)
            {
                if (BlocoDeScript.Value.InitScript) continue;
                if (BlocoDeScript.Value.PreScript) continue;

                var Bloco = BlocoDeScript.Value.Script.Trim();
                SB.Append(Bloco);
                if (!BlocoDeScript.Value.Script.EndsWith(";")) SB.Append(";");
                SB.AppendLine();
                TemPos = true;
            }
            SB.Append("</script>");




            this.JSInitScript = TemInit ? new LiteralWebControl(SBInit.ToString()) : new LiteralWebControl("<!-- InitProc-0 -->");
            this.JSPreScripts = TemPre ? new LiteralWebControl(SBPre.ToString()) : new LiteralWebControl("<!-- PreProc-0 -->");
            this.JSScripts = TemPos ? new LiteralWebControl(SB.ToString()) : new LiteralWebControl("<!-- PosProc-0 -->");




        }

        protected Dictionary<string, BlocoDeScript> BlocosDeScripts { get; } = new();

        public async Task<RetornoDeOperacao<TR>> ObterAPIItem<TR>(string EndPoint, params JsonConverter[] JsonConverters) where TR : class
        {

            var RetRest = await API.GetAsync(EndPoint, ObterToken());

            if (!RetRest.Sucesso)
            {
                var Ret = API.ValidarSchemaErro(RetRest.Exception);
                if (!Ret) return Ret.ToRetornoDeOperacaoException<TR>();

                return API.ParseAPIDataError<TR>(RetRest.Exception);
            }

            var RetVal = API.ValidarSchemaAPI(RetRest.Retorno);
            if (!RetVal) RetVal.ToRetornoDeOperacaoException<TR>();


            return API.ParseAPIData<TR>(RetRest.Retorno, JsonConverters);

        }

        public override void OnPageHandlerExecuted(PageHandlerExecutedContext Context)
        {
            DefinirScripts();
            this.ViewData["title"] = ObterTitulo();
        }
        protected string ObterTitulo()
        {
            if (!_Titulo.IsNullOrEmpty()) return _Titulo;

            var Attrs = this.GetType().GetCustomAttributes(false);
            if (Attrs.OfType<PageTitle>().SafeCount() == 0) return ObterTypeNome();
            return Attrs.OfType<PageTitle>().First().Titulo;

        }

        private string ObterTypeNome()
        {

            var Nome = this.GetType().Name;
            if (Nome.StartsWith("Page", StringComparison.OrdinalIgnoreCase)) Nome = Nome[4..];
            if (Nome.EndsWith("Page", StringComparison.OrdinalIgnoreCase)) Nome = Nome[..4];
            if (Nome.EndsWith("model", StringComparison.OrdinalIgnoreCase)) Nome = Nome[..5];

            return Regex.Replace(Nome, "[a-z][A-Z]", X => $"{X.Value[0]} {char.ToLower(X.Value[1])}");

        }

        protected abstract string ObterToken();

        protected IActionResult TratarErroDeRequest(string EndPoint, Exception Exception, Func<APIRequestErroException, IActionResult> Tratamento)
        {
            var LogCtx = Log.AddVar("EndPoint", EndPoint);

            APIRequestErroException ExceptionTratamento = null;

            if (Exception is APIDefaultException DefaultException)
            {
                LogCtx.Error("Ocorreu um erro obtendo dados do Endpoint.");
                ExceptionTratamento = DefaultException;
            }

            if (Exception is not APIRequestErroException)
            {
                ExceptionTratamento = (APIRequestErroException)LogCtx.ToErrorException(new APIDefaultException("Ocorreu um erro não tratado na API", Exception));
            }

            if (Exception is APIDesserializacaoException DesserializacaoException)
            {
                LogCtx.Error("Ocorreu um erro desserializando um modelo de API.");
                ExceptionTratamento = DesserializacaoException;
            }


            var RetTratamento = Tratamento(ExceptionTratamento);

            return RetTratamento ?? Redirect("/erros/temporario");

        }

        protected void SetPageTitle(string Titulo)
        {
            _Titulo = Titulo;
        }
    }



}
