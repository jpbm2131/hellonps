using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.NPS.Fillers
{
    internal class EnvioRegFiller : DataFiller<EnvioReg>
    {
        public EnvioRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public EnvioRegFiller(DataPackSource DataPackSource, EnvioReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<EnvioReg>

        protected override void Popular(EnvioReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("envioid");
            O.DisparoID = Dados.ObterDataInt("disparoid");
            O.Destino = Dados.ObterDataString("destino");
            O.Status = Dados.ObterEnum<StatusDeEnvio>("status");
            O.DisparadoEm = Dados.ObterDataNullDate("disparado_em");
            O.UltimaAbertura = Dados.ObterDataNullDate("ultima_abertura");
            O.ConcluidoEm = Dados.ObterDataNullDate("concluido_em");
            O.Variaveis = Dados.ObterDataString("variaveis");
            O.SendProto = Dados.ObterDataString("sendproto");
        }

        #endregion
    }
}
