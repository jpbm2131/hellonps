using ANPS.Shared.DTOs.Campanhas;
using Gatilho = ANPS.Site.Core.Models.Campanha.Gatilho;

namespace ANPS.Site.Core.WebControls
{
    internal class PontuacaoGatilhoSetupTab : GatilhoSetupTab
    {

        public PontuacaoGatilhoSetupTab(Gatilho Gatilho) : base(Gatilho)
        {
        }

        protected override void ContruirComponente()
        {
            this.AddClass("js-gs-pontuacao");

            //Instrução
            this.Append("div", "instrucao mb-1").InserirTexto("Quando a etapa receber nota:");
            var Sel = this.Append("select", "form-select form-select mb-1 js-criterio", new TagAttribute("required"));

            Sel.Append("option", null, new TagAttribute("data-nulloption", "true")).InserirTexto("Selecione");
            Sel.Append("option", null, new TagAttribute("value", "1")).InserirTexto("Menor que");
            Sel.Append("option", null, new TagAttribute("value", "2")).InserirTexto("Igual a");
            Sel.Append("option", null, new TagAttribute("value", "3")).InserirTexto("Maior que");

            CriarSelect();

            CriarActionEmail();


        }

        private void CriarSelect()
        {
            var MD = (PontuacaoGatilhoMetaData)Gatilho.MetaData;

            var Sel = this.Append("select", "form-select form-select js-nota mb-3", new TagAttribute("required"));
            Sel.Append("option", null, new TagAttribute("data-nulloption", "true")).InserirTexto("Selecione");

            for (var Idx = MD.Min; Idx <= MD.Max; Idx++)
            {
                Sel.Append("option", null, [
                        new TagAttribute("value", Idx.ToString())
                    ]).InserirTexto($"Nota {Idx}");
            }


        }

    }
}
