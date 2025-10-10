using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class PontuacaoPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected PontuacaoPrwComposer()
        {
        }
        public PontuacaoPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Pontuação");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            var Limites = JDados["limites"] ?? JDados["Limites"];

            if (Limites is null) return CampoRequerido("limites");

            var Min = Limites.Value<int>("de");
            var Max = Limites.Value<int>("ate");

            SB.Append("""<div class="opts-num">""");

            for (int i = Min; i <= Max; i++)
            {
                CriarOption(SB, i);
            }

            SB.Append("</div>");

            return new RetornoDeOperacao<string>(SB.ToString());


        }

        private void CriarOption(StringBuilder SB, int Numero)
        {

            SB.Append($"""<div class="num-opt">{Numero}</div>""");


        }

        #endregion


    }
}
