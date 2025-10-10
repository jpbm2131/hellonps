using System.Web;
using ANPS.Shared.DTOs.Campanhas;
using Gatilho = ANPS.Site.Core.Models.Campanha.Gatilho;

namespace ANPS.Site.Core.WebControls
{
    internal class MultiplaEscolhaGatilhoSetupTab : GatilhoSetupTab
    {

        public MultiplaEscolhaGatilhoSetupTab(Gatilho Gatilho) : base(Gatilho)
        {
        }

        protected override void ContruirComponente()
        {
            this.AddClass("js-gs-multipla-escolha");

            var Container = this.Append("div", "mb-3");

            //Instrução
            Container.Append("div", "instrucao mb-1").InserirTexto("Quando a resposta coincidir com estas opções:");

            var Ul = Container.Append("ul", "mb-0");
            CriarOptions(Ul);

            Container.Append("div", "js-opts-feedback opts-feedback d-none").InserirTexto("Escolha uma ou mais opções");

            CriarActionEmail();


        }

        private void CriarOptions(WebControl Container)
        {

            var MD = (MultiplaEscolhaGatilhoMetaData)Gatilho.MetaData;

            foreach (var Opt in MD.Opcoes)
            {
                var ChkID = Gatilho.MetaData.EtapaID[6..] + Guid.NewGuid().ToString("N")[6..];

                var Div = Container.Append("li").Append("div", "form-check form-check-inline");
                Div.Append("input", "form-check-input", [
                    new TagAttribute("id", ChkID),
                    new TagAttribute("type", "checkbox"),
                    new TagAttribute("value", HttpUtility.HtmlEncode(Opt)),
                    ]);

                Div.Append("label", "form-check-label fw-semibold", new TagAttribute("for", ChkID)).InserirTexto(Opt);
            }


        }
    }
}
