using ANPS.Data.Pesquisas.Fillers;
using ANPS.Shared.Conectores;
using ANPS.Shared.DTOs.Pesquisas;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace ANPS.Data.Pesquisas
{
    public class PesquisasDataLayer : DataLayer
    {
        public PesquisasDataLayer(Conectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }

        public Task<PesquisaReg[]> ObterPesquisas(int ClienteID, bool IncluirArquivadas)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterPesquisas(SQLBuilder, ClienteID, IncluirArquivadas));
            return new PesquisaRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<RetornoDeOperacao<PesquisaReg>> SalvarPesquisa(PesquisaReg Pesquisa)
        {
            return Salvar(new PesquisaSaverSet(Pesquisa));
        }

        public Task<PesquisaReg> ObterPesquisa(int PesquisaID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterPesquisa(SQLBuilder, PesquisaID));
            return new PesquisaRegFiller(DP).ObterObjetoPopuladoAsync();

        }

        public Task<PesquisaReg> ObterPesquisaDaCampanha(int CampanhaID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterPesquisaDaCampanha(CampanhaID));
            return new PesquisaRegFiller(DP).ObterObjetoPopuladoAsync();
        }
    }
}
