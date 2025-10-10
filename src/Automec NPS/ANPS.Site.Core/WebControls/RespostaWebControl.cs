using ANPS.Site.Core.Models.NPS;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public class RespostaWebControl : WebControl
    {
        private readonly Resposta _Resposta;

        public RespostaWebControl(Resposta Resposta)
        {
            _Resposta = Resposta;
        }
        protected override void ContruirComponente()
        {

            this.AddClass("card etapa-card border-0 shadow-sm mb-0");

            var CBody = this.Append("div", "card-body d-flex gap-3");
            CBody.Append("div", "d-inline tipo-icon rounded").Append("i", ObterCardIcone());
            var Div = CBody.Append("div", "w-100");

            var DivEtapa = Div.Append("div", "d-flex justify-content-between align-items-baseline mb-3");
            DivEtapa.Append("div", "fw-semibold").InserirTexto($"{_Resposta.Nome} #{_Resposta.EtapaNumero}");
            DivEtapa.Append("span", "badge text-bg-light border").InserirTexto(_Resposta.Tipo.ToNome());

            Div.Append("div", "mt-1 small text-secondary etapa-texto fs-italic").InserirTexto(_Resposta.Texto);

            Div.Append("hr", "my-2");

            var DivResposta = Div.Append("div");
            DivResposta.Append("i", "bi bi-chat-right-quote me-2 text-muted");
            DivResposta.Append("span").InserirTexto(_Resposta.StrResposta);

        }

        private string ObterCardIcone()
        {
            return "etapa-icon etapa-icon-" + (int)_Resposta.Tipo;
        }
    }
}
