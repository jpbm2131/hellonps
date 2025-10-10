using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;
using Gatilho = ANPS.Site.Core.Models.Campanha.Gatilho;

namespace ANPS.Site.Core.WebControls.TabsGatilhos
{
    internal class ClassificacaoGatilhoSetupTab : GatilhoSetupTab
    {

        public ClassificacaoGatilhoSetupTab(Gatilho Gatilho) : base(Gatilho)
        {
        }

        protected override void ContruirComponente()
        {
            this.AddClass("js-gs-classificacao");

            //Instrução
            this.Append("div", "instrucao mb-1").InserirTexto("Quando a etapa receber menos de:");

            CriarSelect();

            CriarActionEmail();


        }

        private void CriarSelect()
        {
            var MD = (ClassificacaoGatilhoMetaData)Gatilho.MetaData;

            var Sel = this.Append("select", "form-select form-select js-cmb-estrelas mb-3", new TagAttribute("required"));
            Sel.Append("option", null, new TagAttribute("data-nulloption", "true")).InserirTexto("Selecione");

            for (var Idx = 1; Idx <= MD.EstrelasMax; Idx++)
            {
                Sel.Append("option", null, [
                        new TagAttribute("value", Idx.ToString())
                    ]).InserirTexto("estrela".Pluralize("a", "as", Idx, true));
            }


        }

    }
}
