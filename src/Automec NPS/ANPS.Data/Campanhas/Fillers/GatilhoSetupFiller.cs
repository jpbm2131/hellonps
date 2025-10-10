using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Campanhas.Fillers
{
    internal class GatilhoSetupFiller : DataFiller<GatilhoSetupReg>
    {
        public GatilhoSetupFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public GatilhoSetupFiller(DataPackSource DataPackSource, GatilhoSetupReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<GatilhoSetupReg>

        protected override void Popular(GatilhoSetupReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("gatilhoid");
            O.CampanhaID = Dados.ObterDataInt("campanhaid");
            O.JSetup = Dados.ObterDataString("gatilho_setup");
            O.EtapaID = Dados.ObterDataString("etapaid");
        }

        #endregion
    }
}
