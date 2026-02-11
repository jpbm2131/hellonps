using ANPS.Data.Campanhas.Fillers;
using ANPS.Data.Campanhas.Filtros;
using ANPS.Data.Campanhas.SaverSets;
using ANPS.Data.NPS.Fillers;
using ANPS.Lib.Extensoes;
using ANPS.Shared.Conectores;
using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Pnukee.Framework.Net.Utils;
using Raven.Client.Documents;
using Serilog;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace ANPS.Data.Campanhas
{
    public class CampanhasDataLayer : DataLayer
    {
        private readonly IDocumentStore _Raven;
        private readonly IRedisDatabase _Redis;

        private const string RAVEN_KEY_TEMPLATES = "CLIENTES/TEMPLATES";
        private const string REDIS_KEY_DISPAROS_PENDENTES = "FLAGS:DISPAROS_PENDENTES";

        public CampanhasDataLayer(Conectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
            _Raven = Conectores.RavenDB;
            _Redis = Conectores.Redis;
        }

        public Task<CampanhaReg[]> ObterUltimasCampanhas(int DepartamentoID, int Quant)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterUltimasCampanhas(SQLBuilder, DepartamentoID, Quant));
            return new CampanhaRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<CampanhaReg[]> ObterCampanhas(int[] DepartamentosIDs)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterCampanhas(SQLBuilder, DepartamentosIDs));
            return new CampanhaRegFiller(DP).ObterListaPopuladaAsync();

        }

        public Task<RetornoDeOperacao<CampanhaReg>> SalvarCampanha(CampanhaReg Campanha)
        {
            return Salvar(new CampanhaSaverSet(Campanha));
        }

        public Task<CampanhaReg> ObterCampanha(int CampanhaID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterCampanha(SQLBuilder, CampanhaID));
            return new CampanhaRegFiller(DP).ObterObjetoPopuladoAsync();

        }

        public Task<DisparoReg[]> ObterDisparos(int CampanhaID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDisparos(SQLBuilder, CampanhaID));
            return new DisparoRegFiller(DP).ObterListaPopuladaAsync();
        }
        private static string ObterRavenKey(params string[] Partes) => string.Join('/', Partes);

        public async Task<TemplateWPP[]> ObterTemplatesDoCache(int ClienteID)
        {
            using var RSec = _Raven.OpenAsyncSession();
            var Key = ObterRavenKey(RAVEN_KEY_TEMPLATES, ClienteID.ToString());
            return (await RSec.LoadAsync<List<TemplateWPP>>(Key).IgnoreCtx())?.ToArray() ?? [];
        }
        public async Task SalvarTemplatesWPP(int ClienteID, TemplateWPP[] Templates)
        {

            using var RSec = _Raven.OpenAsyncSession();
            var Key = ObterRavenKey(RAVEN_KEY_TEMPLATES, ClienteID.ToString());
            await RSec.StoreAsync(Templates, Key).IgnoreCtx();
            await RSec.SaveChangesAsync().IgnoreCtx();

        }


        public async Task RemoverCacheTemplatesWPP(int ClienteID)
        {
            using var RSec = _Raven.OpenAsyncSession();
            var Key = ObterRavenKey(RAVEN_KEY_TEMPLATES, ClienteID.ToString());
            RSec.Delete(Key);
            await RSec.SaveChangesAsync().IgnoreCtx();
        }

        public Task<RetornoDeOperacao<DisparoReg>> SalvarDisparo(DisparoReg Disparo)
        {
            return Salvar(new DisparoSaverSet(Disparo));
        }

        public Task<RetornoDeOperacao<EnvioReg[]>> SalvarEnvios(EnvioReg[] Envios)
        {
            return SalvarLista(Envios, (Envio) => new EnvioSaverSet(Envio));
        }

        public Task SetarDisparoCriado()
        {
            return _Redis.AddAsync(REDIS_KEY_DISPAROS_PENDENTES, true);
        }

        public Task<CampanhaReg> ObterCampanhaPeloDisparo(int DisparoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterCampanhaPeloDisparo(DisparoID));
            return new CampanhaRegFiller(DP).ObterObjetoPopuladoAsync();
        }

        public Task<RetOk> AumentarFinalizados(int DisparoID, bool ReduzirParciais)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.AumentarFinalizados(DisparoID, ReduzirParciais));
        }

        public Task<RetOk> AumentarParciais(int DisparoID)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.AumentarParciais(DisparoID));
        }

        public Task<RetornoDeOperacao<EnvioReg>> SalvarEnvio(EnvioReg Envio)
        {
            return Salvar(new EnvioSaverSet(Envio));
        }

        public Task<EnvioReg[]> ObterEnvios(FiltrosDeDisparos Filtros, int Pagina, int QuantPorPagina = 100)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterEnvios(SQLBuilder, Filtros, Pagina, QuantPorPagina));
            return new EnvioRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task<int> ObterClienteIDDaCampanha(int CampanhaID)
        {
            return BDConector.ObterFlagAsync(SQLProv.ObterClienteIDDaCampanha(CampanhaID), 0);
        }

        public Task<int> ObterClienteIDDoDisparo(int DisparoID)
        {
            return BDConector.ObterFlagAsync(SQLProv.ObterClienteIDDoDisparo(DisparoID), 0);
        }

        public Task<GatilhoSetupReg[]> ObterGatilhosDaCampanha(int CampanhaID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterGatilhosDaCampanha(SQLBuilder, CampanhaID));
            return new GatilhoSetupFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task<RetOk> RemoverGatilhosOrfaos(int CampanhaID, string[] EtapaIDsDeGatilhosParaManter)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.RemoverGatilhosOrfaos(CampanhaID, EtapaIDsDeGatilhosParaManter));
        }

        public Task<RetOk> RemoverGatilhos(int[] IDsParaExclusao)
        {
            if (!IDsParaExclusao.SafeAny()) return Task.FromResult(new RetOk());
            return BDConector.ExecutarSQLAsync(SQLProv.RemoverGatilhos(IDsParaExclusao));
        }

        public Task<RetornoDeOperacao<GatilhoSetupReg[]>> SalvarGatilhos(GatilhoSetupReg[] Gatilhos)
        {
            return SalvarLista(Gatilhos, (Item) => new GatilhoSetupRegSaverSet(Item));
        }
        public Task<EnvioReg[]> ObterDisparosPendentes()
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDisparosPendentes(SQLBuilder));
            return new EnvioRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task<DisparoReg[]> ObterDisparosPelosIDs(int[] DisparoIDs)
        {
            if (!DisparoIDs.SafeAny()) return Task.FromResult(Array.Empty<DisparoReg>());

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDisparosPelosIDs(SQLBuilder, DisparoIDs));
            return new DisparoRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task<CampanhaReg[]> ObterCampanhasPelosIDs(int[] CampanhasIDs)
        {
            if (!CampanhasIDs.SafeAny()) return Task.FromResult(Array.Empty<CampanhaReg>());

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterCampanhasPelosIDs(SQLBuilder, CampanhasIDs));
            return new CampanhaRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task RegistrarErroEnvio(int EnvioID, string ErroMensagem)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.RegistrarErroEnvio(EnvioID, ErroMensagem));
        }

        public Task<RetOk> IncrementarContadorErroDisparo(int DisparoID)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.IncrementarContadorErroDisparo(DisparoID));
        }

        public Task<RetOk> RegistrarEnvioDisparado(int EnvioID, string Proto)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.RegistrarEnvioDisparado(EnvioID, Proto));
        }


        public async Task<KeyValuePair<int, int>[]> ObterNPSDasCampanhas(int ClienteID)
        {
            using var Tbl = await BDConector.ObterDataTableAsync(SQLProv.ObterNPSDasCampanhas(ClienteID));
            return Tbl.ToArray(X => new KeyValuePair<int, int>((int)X["campanhaid"], (int)X["nps_geral"]));
        }

        public async Task<KeyValuePair<int, int>[]> ObterTotalDisparosDasCampanhas(int ClienteID)
        {
            using var Tbl = await BDConector.ObterDataTableAsync(SQLProv.ObterTotalDisparosDasCampanhas(ClienteID));
            return Tbl.ToArray(X => new KeyValuePair<int, int>((int)X["campanhaid"], (int)X["disparos"]));
        }

        public async Task<KeyValuePair<int, int>[]> ObterAberturas(int ClienteID)
        {
            using var Tbl = await BDConector.ObterDataTableAsync(SQLProv.ObterAberturas(ClienteID));
            return Tbl.ToArray(X => new KeyValuePair<int, int>((int)X["campanhaid"], (int)X["aberturas"]));
        }

        public async Task<int?> ObterNPSDaCampanha(int CampanhaID)
        {
            var Valor = await BDConector.ObterFlagAsync<int>(SQLProv.OberNPSDaCampanha(CampanhaID), -101).IgnoreCtx();
            if (Valor == -101) return null;

            return Valor;


        }

        public async Task<InfoDisparos> ObterDadosDisparosGlobal(int ClienteID)
        {
            using var Tbl = await BDConector.ObterDataTableAsync(SQLProv.ObterDadosDisparosGlobal(ClienteID)).IgnoreCtx();
            if (Tbl.Rows.Count == 0) return new InfoDisparos();

            return new InfoDisparos()
            {
                Disparos = (int)Tbl.Rows[0]["disparos"],
                Parciais = (int)Tbl.Rows[0]["parciais"],
                Completadas = (int)Tbl.Rows[0]["completadas"]
            };

        }

        public async Task<int?> ObterNPSGlobal(int ClienteID)
        {
            var Valor = await BDConector.ObterFlagAsync<int>(SQLProv.ObterNPSGlobal(ClienteID), -101).IgnoreCtx();
            if (Valor == -101) return null;

            return Valor;
        }

        public async Task<HistoricoNPS[]> ObterLongoDoTempo(int ClienteID)
        {
            using var TBL = await BDConector.ObterDataTableAsync(SQLProv.ObterLongoDoTempo(ClienteID)).IgnoreCtx();
            return TBL.ToArray(X => new HistoricoNPS()
            {
                DataReferencia = ((DateTime)X["data"]).SomenteData(),
                NPS = (int)X["nota_mes"]
            });
        }


        public Task SetarDisparosDisparados(int[] DisparosIDs)
        {
            if (!DisparosIDs.Any()) return Task.CompletedTask;
            return BDConector.ExecutarSQLAsync(SQLProv.SetarDisparosDisparados(DisparosIDs));
        }

        public async Task<int> CalcularTotalDePaginas(FiltrosDeDisparos Filtros, int QuantPorPagina)
        {
            var Total = await BDConector.ObterFlagAsync<long>(SQLProv.CalcularTotalDePaginas(SQLBuilder, Filtros, QuantPorPagina), 0).IgnoreCtx();
            if (Total == 0) return 0;
            return (int)Math.Ceiling((double)Total / QuantPorPagina);
        }
    }
}
