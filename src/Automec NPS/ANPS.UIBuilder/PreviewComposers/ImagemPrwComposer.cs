using System.Text;
using ANPS.UIBuilder.Helpers;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal class ImagemPrwComposer : PreviewComposerBase
    {
        protected ImagemPrwComposer()
        {
        }

        public ImagemPrwComposer(INPSUIStore Storer) : base(Storer)
        {
        }

        #region Overrides of PreviewComposerBase

        public override bool CanParse(JToken J)
        {
            return CanParse(J, "Imagem");
        }

        public override RetornoDeOperacao<string> CriarConteudoHtml(JObject JDados, int EtapaIndex = 0)
        {

            var Texto = JDados.ValueOr<string>("descricao", null);
            if (Texto.IsNullOrEmpty()) return base.CampoRequerido("descricao");

            var ID = JDados.Value<string>("id");

            var SB = new StringBuilder();

            base.CriarDescricao(SB, Texto);

            var Imagem = JDados.ValueOr<string>("imagem", null);
            if (Imagem.IsNullOrEmpty()) return base.CampoRequerido("imagem");

            SB.Append($"""<img class="etp-img" src="{Imagem}" />""");

            return new RetornoDeOperacao<string>(SB.ToString());
        }

        #endregion


    }
}
