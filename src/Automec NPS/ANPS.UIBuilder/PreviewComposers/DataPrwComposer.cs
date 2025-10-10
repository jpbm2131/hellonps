using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class DataPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected DataPrwComposer()
        {
        }


        public DataPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Data");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            var JMax = JDados["maxData"];
            var JMin = JDados["minData"];

            var Max = string.Empty;
            var Min = string.Empty;

            if (JMax is not null)
            {
                Max = JMax.Value<bool>("usarDataAtual")
                    ? $""" max="{DateTime.Now.ToISO()[..10]}" """
                    : $""" max="{JMax.Value<DateTime>("data").ToISO()[..10]}" """;
            }

            if (JMin is not null)
            {
                Min = JMax.Value<bool>("usarDataAtual")
                    ? $""" min="{DateTime.Now.ToISO()[..10]}" """
                    : $""" min="{JMin.Value<DateTime>("data").ToISO()[..10]}" """;
            }

            SB.Append("<div>");
            SB.Append($"""<input type="date" id="{ID.Replace("-", "")}" {Min} {Max} />""");
            SB.Append("</div>");
            return new RetornoDeOperacao<string>(SB.ToString());


        }

        #endregion


    }
}
