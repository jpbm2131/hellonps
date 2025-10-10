using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class EscolhaUnicaPrwComposer : PreviewComposerBase
    {
        #region Implementation of IPreviewComposer

        protected EscolhaUnicaPrwComposer()
        {
        }

        public EscolhaUnicaPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Escolha Única");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {


            var Texto = JDados.Value<string>("descricao");
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            var Opts = JDados["opcoes"] ?? JDados["Opcoes"];
            if (Opts is null) return base.CampoRequerido("opcoes");

            SB.Append("""<div class="options">""");

            var Idx = 0;
            foreach (JToken Opt in Opts)
            {
                Idx++;
                CriarOption(SB, Opt, Idx, EtapaIndex);
            }
            SB.Append("</div>");

            return new RetornoDeOperacao<string>(SB.ToString());


        }

        private void CriarOption(StringBuilder SB, JToken Opt, int Idx, int EtapaIdx)
        {


            //    <div class="opt-form">
            //    <input type="radio" class="form-check-input" name="cr-l">
            //    <label class="form-check-label" contenteditable="true">Muito insatisfeito</label>
            //    </div>

            SB.Append("""<div class="opt-form">""");
            SB.Append($"""<input type="radio" class="form-check-input" id="opt{Idx}_{EtapaIdx}"  value="{WebUtility.HtmlEncode(Opt.Value<string>())}" name="cr-l{EtapaIdx}" />""");
            SB.Append($"""<label class="form-check-label" for="opt{Idx}_{EtapaIdx}">{Opt.Value<string>()}</label>""");
            SB.Append("</div>");


        }

        #endregion


    }
}
