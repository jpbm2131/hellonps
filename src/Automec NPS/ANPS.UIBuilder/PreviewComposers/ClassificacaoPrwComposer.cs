using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class ClassificacaoPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected ClassificacaoPrwComposer() : base()
        {

        }

        public ClassificacaoPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Classificação");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            var JEstrelas = JDados["estrelas"] ?? JDados["Estrelas"];

            if (JEstrelas is null) return CampoRequerido("estrelas");

            var Estrelas = JEstrelas.Value<int>();

            SB.Append("""<div class="star-rating">""");

            for (int i = 1; i <= Estrelas; i++)
            {
                //Haverá inversão dos números por conta do CSS;
                CriarOption(SB, Estrelas - i + 1);
            }

            SB.Append("</div>");

            return new RetornoDeOperacao<string>(SB.ToString());


        }

        private void CriarOption(StringBuilder SB, int Numero)
        {

            SB.Append($"""              
                 <div class="star" data-estrela-num="{Numero}">
                  <svg viewBox="0 0 24 24" class="star-icon">
                    <path d="M12 2.5l2.9 5.88 6.49.94-4.7 4.58 1.11 6.47L12 17.77 6.2 20.37l1.11-6.47-4.7-4.58 6.49-.94L12 2.5z"/>
                  </svg>
                </div>
                """);




        }

        #endregion


    }
}
