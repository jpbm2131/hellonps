using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class HoraPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected HoraPrwComposer()
        {
        }
        public HoraPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Hora");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            var JMax = JDados["maxHora"];
            var JMin = JDados["minHora"];

            var Max = string.Empty;
            var Min = string.Empty;

            if (JMax is not null)
            {
                Max = $""" max="{JMax.Value<string>()}" """;
            }

            if (JMin is not null)
            {
                Min = $""" min="{JMin.Value<string>()}" """;
            }

            SB.Append("<div>");
            SB.Append($"""<input type="time" id="{ID.Replace("-", "")}" {Min} {Max} />""");
            SB.Append("</div>");
            return new RetornoDeOperacao<string>(SB.ToString());


        }

        #endregion


    }
}
