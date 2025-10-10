using ANPS.Lib.JsonConverters;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Pesquisas;
using ANPS.Site.Core.Models.NPS;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;

namespace ANPS.Site.Pages.NPS
{
    public class ReportModel : AuthPage
    {
        public ReportModel(Sistema.Sistema Sistema) : base(Sistema)
        {

        }

        public async Task<IActionResult> OnGetAsync([FromRoute] int NPSID)
        {

            var Ret = await ObterAPIItem<NPSSessao>($"/v1/nps/{NPSID}/visualizar",
                new EnumInfoJsonConverter<TiposDeEtapas>(),
                new EnumInfoJsonConverter<StatusDeEnvio>());

            if (!Ret)
            {
                this.ReportFail = true;
                return Page();
            }

            this.Dados = Ret.Retorno;

            DefinirLogo();
            DefinirEtapas();
            CalcularExibicaoNPS();

            return Page();
        }

        private void CalcularExibicaoNPS()
        {

            if (!Dados.IndiceNPS.Calculado)
            {
                this.ValorIndiceNPS = "N/D";
                return;
            }

            this.ValorIndiceNPS = Dados.IndiceNPS?.Valor.ToString();
            this.ProgBarCorCss = this.CorDaBarra(Dados.IndiceNPS.Valor!.Value);
            this.ProgBarValue = MapearEscala100NPS(Dados.IndiceNPS.Valor!.Value);
        }

        private double MapearEscala100NPS(double IndiceNPS)
        {
            var X = (IndiceNPS + 100.0) / 2.0;
            return Math.Clamp(X, 0.0, 100.0);
        }

        private void DefinirEtapas()
        {
            var Controls = new List<WebControl>();

            foreach (Resposta Resposta in Dados.Respostas)
            {
                var Col = new WebControl("div", "col");
                Col.Controls.Add(new RespostaWebControl(Resposta));
                Controls.Add(Col);
            }

            this.Etapas = Controls.ToArray();

        }

        private void DefinirLogo()
        {

            if (!Dados.Pesquisa.Logo.IsNullOrEmpty())
            {
                this.PesquisaImagem = $"data:{Dados.Pesquisa.LogoMime};base64,{Dados.Pesquisa.Logo}";
                return;
            }




            this.PesquisaImagem = "/assets/images/default-logo.png";

        }

        public string CorDaBarra(double IndiceNPS)
        {
            if (IndiceNPS < 0) return "bg-danger";
            if (IndiceNPS <= 30) return "bg-warning";   // use 50 se quiser ser conservador
            return "bg-success";
        }

        public NPSSessao Dados { get; private set; }

        public bool ReportFail { get; private set; }
        public string PesquisaImagem { get; private set; }
        public WebControl[] Etapas { get; private set; }
        public string ValorIndiceNPS { get; set; }
        public double ProgBarValue { get; set; }
        public string ProgBarCorCss { get; set; } = string.Empty;
    }



}
