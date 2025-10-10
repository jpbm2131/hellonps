using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class TextoPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected TextoPrwComposer()
        {
        }

        public TextoPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Texto");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            return new RetornoDeOperacao<string>(SB.ToString());


        }

        #endregion


    }
}
