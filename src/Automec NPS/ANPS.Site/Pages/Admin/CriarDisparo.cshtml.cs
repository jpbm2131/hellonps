using System.Text;
using ANPS.Lib.Bases;
using ANPS.Site.Core.Models.Campanha;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Pnukee.Framework.Net;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Criar Disparo")]
    public class CriarDisparoModel : AuthPage
    {
        public CriarDisparoModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        protected override bool ConfirmarPermissao()
        {
            return this.Sessao.EhPermitido("efetuar_disparos");
        }

        public async Task<IActionResult> OnGetAsync([FromQuery(Name = "c")] string CampanhaBase64, [FromRoute] int CampanhaID, [FromQuery(Name = "u")] string AtualizarTemplates)
        {
            var Q = string.Empty;

            if (!string.IsNullOrEmpty(AtualizarTemplates))
            {
                Q = "?IgnorarCache=true";
            }

            var TemplatesRet = await ObterAPIItem<TemplateWPP[]>($"/v1/campanhas/whatsapp/templates{Q}");
            if (!TemplatesRet)
            {
                Log.Error(TemplatesRet.Exception, "Não foi possível obter os templates WPP do endpoint");
                return Redirect("/erro");
            }

            this.NPSLinkPrefixo = Sistema.Configs.Gerais.NPSLinkPrefixo;
            CarregarOptionsTemplates(TemplatesRet.Retorno);

            ConverterCampanhaBase64(CampanhaBase64);

            this.CampanhaID = CampanhaID;

            return Page();

        }

        public int CampanhaID { get; private set; }

        private void ConverterCampanhaBase64(string CampanhaBase64)
        {

            if (CampanhaBase64.IsNullOrEmpty()) return;

            try
            {

                var J = Encoding.UTF8.GetString(Convert.FromBase64String(CampanhaBase64));
                var Dados = JsonConvert.DeserializeObject<ObjetoNomeIndex>(J);
                this.Campanha = Dados;
            }
            catch (Exception Ex)
            {
                Log.Error(Ex, "Não foi possível converter os dados Base64 da campanha");
            }


        }

        public bool ContenDadosCampanha => Campanha is not null;
        public ObjetoNomeIndex Campanha { get; private set; }

        private void CarregarOptionsTemplates(TemplateWPP[] Templates)
        {
            if (!Templates.Any())
            {
                this.TemplatesWppOk = false;
                return;
            }


            var SB = new StringBuilder();

            SB.Append("<option data-nulloption=\"true\"></option>");

            foreach (var Template in Templates)
            {
                SB.Append($"""<option value="{Template.GatewayTemplateID}">{Template.Nome}</option>""");
            }


            this.JsonTemplates = JsonConvert.SerializeObject(Templates.Select(X => new
            {
                X.GatewayTemplateID,
                X.DadosTemplate
            }));


            this.TemplatesOptions = new LiteralWebControl(SB.ToString());
            this.TemplatesWppOk = true;

        }

        public string JsonTemplates { get; set; }

        public LiteralWebControl TemplatesOptions { get; private set; }
        public bool TemplatesWppOk { get; private set; }
        public string NPSLinkPrefixo { get; set; }
    }
}
