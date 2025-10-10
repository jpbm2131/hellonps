using System.Text;
using ANPS.Lib.JsonConverters;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Site.Core.JsonConverters;
using ANPS.Site.Core.Models.Campanha;
using ANPS.Site.Core.Models.Identidades;
using ANPS.Site.Core.Models.Pesquisas;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using ANPS.Site.Core.WebControls.Grids;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SD.BackOffice.Code.Gerais;
using Campanha = ANPS.Site.Core.Models.Campanha.Campanha;
using Gatilho = ANPS.Site.Core.Models.Campanha.Gatilho;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Campanha")]
    public class CampanhaModel : AuthPage
    {
        public CampanhaModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public async Task<IActionResult> OnGetAsync(int CampanhaID)
        {

            var DadosRet = await ObterAPIItem<DadosDeCampanha>($"/v1/campanhas/campanha/{CampanhaID}", [
                new EnumInfoJsonConverter<StatusDeDisparos>(),
                new EnumInfoJsonConverter<CanaisDeDisparo>(),
                new GatilhoMetaDataJsonConverter()
            ]);

            if (!DadosRet) return Redirect("/campanhas?redirected=true");

            this.DadosCampanha = DadosRet.Retorno;

            this.Campanha = DadosRet.Retorno.Campanha;
            this.Pesquisa = DadosRet.Retorno.Pesquisa;
            this.Disparo = DadosRet.Retorno.Disparos;
            this.Setorizacao = DadosRet.Retorno.Setorizacao;

            this.DisparosGrid = new GridDisparos(this.Disparo.Disparos);


            MontarEsquemaDeGatilhos(DadosRet.Retorno);
            RenderizarDadosGraficos(DadosRet.Retorno.GraphData);

            this.PermiteEditarPesquisa = Sessao.EhPermitido("mgr_pesquisa");
            this.PermiteEditarGatilhos = Sessao.EhPermitido("gerenciar_gatilhos");
            this.PermiteCriarDisparos = Sessao.EhPermitido("efetuar_disparos");

            //var DadosTemplates = 

            return Page();
        }

        private void RenderizarDadosGraficos(GraphData GraphData)
        {
            var Cfgs = new JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Formatting = Formatting.Indented
            };

            this.JsonGraph = JsonConvert.SerializeObject(GraphData, Cfgs);

        }



        private void MontarEsquemaDeGatilhos(DadosDeCampanha Dados)
        {

            this.EtapasDeGatilho = Dados.EtapasDeGatilho.Select(X => new GatilhosEtapasWebControl(X, ObterQuantSetups(X.ID, Dados.Gatilhos))).ToArray();
            this.TabsGatilhos = Dados.Gatilhos.Select(X => new TabGatilhoWebControl(X)).ToArray();

            DescarregarJsonOperadores(Dados.OperadoreDeGatilho);
            DescarregarJsonSetups(Dados);

            this.BlocosDeScripts.Add("CampanhaID", new BlocoDeScript($"window.appConfigs = window.appConfigs ?? {{}}; window.appConfigs.campanhaID = {Dados.Campanha.RegistroID};", PosicoesDeScript.POS_SCRIPTS_PAGINA));

        }

        private void DescarregarJsonSetups(DadosDeCampanha Dados)
        {
            if (!Dados.Gatilhos.Any())
            {
                this.JsonGatilhos = "[]";
                return;
            }

            var Obj = new List<object>();

            foreach (Gatilho Gatilho in Dados.Gatilhos)
            {
                var Stps = (Gatilho.Setups ?? []).Select(Y => JsonConvert.DeserializeObject<object[]>(Y.JSetup)).SelectMany(X => X).ToArray();

                Obj.Add(new
                {
                    GatilhoEtapaID = Gatilho.MetaData.EtapaID,
                    Gatilho.MetaData.Tipo,
                    Setups = Stps
                });

                this.TotalGatilhos += Stps.Length;
            }


            this.JsonGatilhos = JsonConvert.SerializeObject(Obj);

        }



        private void DescarregarJsonOperadores(ContatoUsuario[] OperadoreDeGatilho)
        {
            this.JsonUserEmails = JsonConvert.SerializeObject(OperadoreDeGatilho.OrderBy(X => X.Nome).ToArray());
        }

        public string JsonUserEmails { get; private set; }
        public string JsonGatilhos { get; private set; }

        private static int ObterQuantSetups(string EtapaID, Gatilho[] TodosGatilhos)
        {
            return TodosGatilhos.FirstOrDefault(X => X.MetaData.EtapaID.Equals(EtapaID)).Setups.Length;
        }

        public TabGatilhoWebControl[] TabsGatilhos { get; private set; }

        public GatilhosEtapasWebControl[] EtapasDeGatilho { get; private set; }

        public Setorizacao Setorizacao { get; private set; }

        public DadosDeCampanha DadosCampanha { get; private set; }
        public string JsonGraph { get; private set; }

        public DisparosData Disparo { get; private set; }

        public PesquisaViewModel Pesquisa { get; private set; }

        public Campanha Campanha { get; private set; }
        public GridDisparos DisparosGrid { get; set; }
        public int TotalGatilhos { get; set; }
        public bool SemDepartamento { get; set; }
        public bool PermiteEditarPesquisa { get; set; }
        public bool PermiteEditarGatilhos { get; set; }
        public bool PermiteCriarDisparos { get; set; }

        public string CalcularBase64Campanha()
        {
            var J = JsonConvert.SerializeObject(new
            {
                DadosCampanha.Campanha.RegistroID,
                DadosCampanha.Campanha.Nome
            });

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(J));

        }
    }
}
