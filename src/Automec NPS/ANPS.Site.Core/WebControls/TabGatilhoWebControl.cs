using ANPS.Site.Core.Models.Campanha;
using ANPS.Site.Core.WebControls.TabsGatilhos;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public class TabGatilhoWebControl : WebControl
    {
        private readonly Gatilho _Gatilho;

        public TabGatilhoWebControl(Gatilho Gatilho)
        {
            _Gatilho = Gatilho;
        }

        protected override void ContruirComponente()
        {
            this.AddClass("tab-pane fade");
            this.AddAttribute(new TagAttribute("role", "tabpanel"));

            this.ID = $"Etapa_gtlh_tab_{_Gatilho.MetaData.EtapaID}";

            var Wrapper = this.Append("div");

            ConstruirSetups(Wrapper);
            ConstruirControles(Wrapper);

        }

        private void ConstruirSetups(WebControl Container)
        {
            var Tipo = _Gatilho.MetaData.Tipo.ToLowerInvariant().RemoverAcentos();
            GatilhoSetupTab Cnt = Tipo switch
            {
                "resposta longa" => new RespostaLongaGatilhoSetupTab(_Gatilho),
                "multipla escolha" => new MultiplaEscolhaGatilhoSetupTab(_Gatilho),
                "escolha unica" => new EscolhaUnicaGatilhoSetupTab(_Gatilho),
                "classificacao" => new ClassificacaoGatilhoSetupTab(_Gatilho),
                "pontuacao" => new PontuacaoGatilhoSetupTab(_Gatilho),
                _ => new RespostaLongaGatilhoSetupTab(_Gatilho)
            };

            Container.Controls.Add(Cnt);
        }

        private void ConstruirControles(WebControl Container)
        {
            var Div = Container.Append("div");

            Div.Append("hr");
            var Btn = Div.Append("button", "ladda-button btn btn-sm btn-primary js-spin-button w-100 d-block js-btn-gatilho-save", [
                new TagAttribute("data-style", "zoom-in"),
                new TagAttribute("data-etapa-id", _Gatilho.MetaData.EtapaID),
                new TagAttribute("data-etapa-tipo", _Gatilho.MetaData.Tipo)
                ])
                  .InserirTexto("Salvar Gatilho");

            var Tipo = _Gatilho.MetaData.Tipo.ToLowerInvariant().RemoverAcentos();
            string[] SemBotoes = ["resposta longa"];
            if (SemBotoes.Any(X => X.Equals(Tipo, StringComparison.InvariantCultureIgnoreCase))) return;

            Btn.AddClass("mb-3");

            var Grp = Div.Append("div", "btn-group w-100");
            for (var Idx = 1; Idx <= 3; Idx++)
            {
                var ID = $"memoria_{_Gatilho.MetaData.EtapaID}-{Idx}";

                var Opt = Grp.Append("input", "btn-check js-btn-gatilho-memoria", [
                        new TagAttribute("type", "radio"),
                        new TagAttribute("name", $"memoria_{_Gatilho.MetaData.EtapaID}"),
                        new TagAttribute("id", ID),
                        new TagAttribute("autocomplete", "off"),
                        new TagAttribute("data-etapaid", _Gatilho.MetaData.EtapaID),
                        new TagAttribute("value", Idx.ToString()),
                    ]);

                if (Idx == 1) Opt.AddAttribute(new TagAttribute("checked"));

                var Lbl = Grp.Append("label", "btn btn-light", [
                        new TagAttribute("for", ID)
                    ]).InserirTexto($"Gatilho {Idx}");

                if (Idx > 1) Lbl.AddClass("disabled");
            }

        }
    }
}
