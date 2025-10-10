using ANPS.Site.Core.Models.Campanha;

namespace ANPS.Site.Core.WebControls
{
    internal class RespostaLongaGatilhoSetupTab : GatilhoSetupTab
    {
        public RespostaLongaGatilhoSetupTab(Gatilho Gatilho) : base(Gatilho)
        {
        }

        protected override void ContruirComponente()
        {
            this.AddClass("js-gs-resposta-longa");

            //Instrução
            this.Append("div", "instrucao mb-1").InserirTexto("Quando houver descrição com mais de");

            //Quant chars input
            var Row = this.Append("div", "row");
            Row.Append("div", "col-3 mb-3")
               .Append("input", "js-quant-chars form-control", [
                    new TagAttribute("type", "number"),
                    new TagAttribute("min", "1"),
                    new TagAttribute("required"),
               ]);

            Row.Append("div", "col-9 instrucao instrucao-inline").InserirTexto("caracteres:");

            CriarActionEmail();


        }


    }
}
