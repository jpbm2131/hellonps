using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class RespostaLongaPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected RespostaLongaPrwComposer()
        {
        }
        public RespostaLongaPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Resposta Longa");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            SB.Append("<div>");
            SB.Append($"""<textarea id="{ID.Replace("-", "")} rows="10"></textarea>""");
            SB.Append("</div>");

            return new RetornoDeOperacao<string>(SB.ToString());


        }

        #endregion


    }
}
