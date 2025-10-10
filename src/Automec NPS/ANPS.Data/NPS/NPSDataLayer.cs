using ANPS.Data.NPS.Fillers;
using ANPS.Data.NPS.SaverSets;
using ANPS.Lib.Extensoes;
using ANPS.Shared.Conectores;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.NPS;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace ANPS.Data.NPS
{
    public class NPSDataLayer : DataLayer
    {
        public NPSDataLayer(Conectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }
        public Task<EnvioReg> ObterEnvioDeConvite(int DisparoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterEnvio(SQLBuilder, DisparoID));
            return new EnvioRegFiller(DP).ObterObjetoPopuladoAsync();
        }

        public Task SetarAbertura(int EnvioID)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.SetarAbertura(EnvioID)).IgnoreCtx();
        }

        public Task<SessaoNPSReg> ObterSessaoNPS(int RespostaNPSID, bool AutoCriar)
        {
            try
            {
                using var DP = new ADODataPackSource(BDConector, SQLProv.ObterSessaoNPS(RespostaNPSID, AutoCriar));
                return new SessaoNPSRegFiller(DP).ObterObjetoPopuladoAsync();
            } catch (Exception Ex)
            {
                Log.Error(Ex, "Não há envio com o ID {ID}", RespostaNPSID);
                return null;
            }
        }

        public Task<RetornoDeOperacao<SessaoNPSReg>> SalvarSessao(SessaoNPSReg Sessao)
        {
            return Salvar(new SessaoNPSRegSaverSet(Sessao));
        }

        public Task<RetOk> FinalizarSessao(int SessaoID)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.FinalizarSessao(SessaoID));
        }

        public Task<RetOk> SalvarNPSDaSessao(int SessaoID, double NPS)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.SalvarNPSDaSessao(SessaoID, NPS));
        }
    }
}
