using System.Text;
using ANPS.Site.Core.Models.Estrutural;
using ANPS.Site.Core.Models.Pesquisas;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Mvc;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Criar Campanha")]
    public class CriarCampanhaModel : AuthPage
    {
        public CriarCampanhaModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }
        protected override bool ConfirmarPermissao()
        {
            return this.Sessao.EhPermitido("criar_campanha");
        }
        public async Task<IActionResult> OnGetAsync()
        {

            var T1 = this.CarregarPesquisas();
            var T2 = this.CarregarEstabelecimentos();

            await Task.WhenAll(T1, T2);

            if (this.RedirecionarErro) return Redirect("/erro");

            MontarCardPesquisas();
            MontarEstabelecimentosOpts();

            return Page();

        }

        private void MontarEstabelecimentosOpts()
        {
            if (!this.Estabelecimentos.Any()) return;

            var SB = new StringBuilder();
            SB.Append("<option data-nulloption=\"true\" selected>Selecione o estabelecimento</option>");


            foreach (Estabelecimento Estabelecimento in this.Estabelecimentos)
            {
                SB.Append($"<option value=\"{Estabelecimento.RegistroID}\">{Estabelecimento.Nome}</option>");
            }

            this.EstabelecimentOptions = new LiteralWebControl(SB.ToString());


        }

        public LiteralWebControl EstabelecimentOptions { get; private set; }

        private async Task CarregarEstabelecimentos()
        {

            var PesquisasRet = await ObterAPIItem<Estabelecimento[]>("/v1/estrutural/estabelecimentos?escopado=true");
            if (!PesquisasRet)
            {
                Log.Error(PesquisasRet.Exception, "Ocorreu um erro carregando dos departamentos");
                this.RedirecionarErro = true;
            }

            this.Estabelecimentos = PesquisasRet.Retorno.OrderBy(X => X.Nome).ToArray();

        }

        public Estabelecimento[] Estabelecimentos { get; private set; }

        private void MontarCardPesquisas()
        {
            if (!this.Pesquisas.Any()) return;

            var SB = new StringBuilder();
            SB.Append("<option></option>");

            var PesquisasOrdenadas = Pesquisas.OrderBy(X => X.Nome).ToArray();

            foreach (PesquisaViewModel Pesquisa in PesquisasOrdenadas)
            {
                SB.Append($"<option value=\"{Pesquisa.RegistroID}\">{Pesquisa.Nome}</option>");
            }

            this.PesquisasOptions = new LiteralWebControl(SB.ToString());

        }

        public LiteralWebControl PesquisasOptions { get; set; }

        private async Task CarregarPesquisas()
        {
            var PesquisasRet = await ObterAPIItem<PesquisaViewModel[]>("/v1/pesquisas");
            if (!PesquisasRet)
            {
                Log.Error(PesquisasRet.Exception, "Ocorreu um erro carregando as pesquisas");
                this.RedirecionarErro = true;
            }

            this.Pesquisas = PesquisasRet.Retorno.Where(x => x.Ativa).ToArray();

        }

        public PesquisaViewModel[] Pesquisas { get; set; }

        public bool RedirecionarErro { get; private set; }
    }
}
