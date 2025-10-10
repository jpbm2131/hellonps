using ANPS.Shared.DTOs.Pesquisas;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public class GatilhosEtapasWebControl : WebControl
    {
        private readonly IEtapaDeGatilho _Etapa;
        private readonly int _QuantGatilhos;

        public GatilhosEtapasWebControl(IEtapaDeGatilho Etapa, int QuantGatilhos) : base("li", "nav-item", new TagAttribute("role", "presentation"))
        {
            _Etapa = Etapa;
            _QuantGatilhos = QuantGatilhos;
        }

        protected override void ContruirComponente()
        {
            var Lnk = this.Append("a", "nav-link js-etapa-tab-item", [
                new TagAttribute("href",$"#Etapa_gtlh_tab_{_Etapa.ID}"),
                new TagAttribute("data-bs-toggle","tab"),
                new TagAttribute("aria-selected","false"),
                new TagAttribute("tabindex","-1"),
                new TagAttribute("role","tab"),
                new TagAttribute("data-etapaid",_Etapa.ID)
            ]);

            var Icone = _Etapa.TipoString.ToLowerInvariant().RemoverAcentos().Replace(" ", "-");

            Lnk.Append("i", $"etapa-icon icon-{Icone} me-2");
            Lnk.Append("small", "etapa-num").InserirTexto($"[#{_Etapa.EtapaNumero}] - ");
            Lnk.Controls.Add(new LiteralWebControl(_Etapa.Titulo.Ou("N/D")));
            Lnk.Append("span", "badge bg-info bg-opacity-20 text-info ms-auto", new TagAttribute("id", $"Badge_{_Etapa.ID}")).InserirTexto(_QuantGatilhos.ToString());

        }
    }
}
