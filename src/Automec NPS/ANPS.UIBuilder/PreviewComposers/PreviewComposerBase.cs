using System.Text;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal abstract class PreviewComposerBase : IPreviewComposer
    {
        private readonly INPSUIStore _Storer;

        protected PreviewComposerBase()
        {

        }

        protected PreviewComposerBase(INPSUIStore Storer)
        {
            _Storer = Storer ?? throw new ArgumentNullException(nameof(Storer));
        }
        #region Implementation of IPreviewComposer

        public abstract bool CanParse(JToken J);
        public abstract RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0);

        public bool CanParse(JToken J, string Tipo)
        {
            if (J["tipo"] is null) return false;
            var TP = J["tipo"];

            return TP.Value<string>().Equals(Tipo, StringComparison.InvariantCultureIgnoreCase);

        }

        public async Task<RetornoDeOperacao<string>> ComporPreview(JToken JDados)
        {
            var ID = JDados.Value<string>("id");

            var Ret = CriarConteudoHtml((JObject)JDados);
            if (!Ret) return Ret;

            var EhRequerido = CheckBotaoRequerido((JObject)JDados);
            var Logo = ObterLogo((JObject)JDados);
            var Rodape = ObterRodape((JObject)JDados);

            var SalvaOk = await _Storer.SalvarPreview(ID, JsonConvert.SerializeObject(new
            {
                data = DateTime.Now,
                contentHtml = Ret.Retorno,
                ehRequerido = EhRequerido,
                logo = Logo,
                rodape = Rodape
            })).IgnoreCtx();

            if (!SalvaOk) return SalvaOk.ToRetornoDeOperacaoException<string>();

            return new RetornoDeOperacao<string>(ID);
        }

        private string ObterRodape(JObject JDados)
        {
            return JDados["Footer"] is not null ? JDados.Value<string>("Footer") : string.Empty;
        }

        private string ObterLogo(JObject JDados)
        {
            return JDados["Logo"] is not null ? JDados.Value<string>("Logo") : null;
        }

        private bool CheckBotaoRequerido(JObject JDados)
        {
            return JDados["Requerida"] is not null && JDados.Value<bool>("Requerida");
        }

        #endregion

        protected RetornoDeOperacao<string> CampoRequerido(string Campo)
        {
            return new RetornoDeOperacao<string>(new BadRequestException($"Campo requerido: {Campo}"));
        }


        protected void CriarDescricao(StringBuilder SB, string Texto)
        {
            SB.Append(@"<div class=""descricao"">");
            SB.Append(Texto);
            SB.Append("</div>");

        }
    }
}
