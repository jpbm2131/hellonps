using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Campanhas.SaverSets
{
    internal class GatilhoSetupRegSaverSet : SaverSet<GatilhoSetupReg>
    {
        public GatilhoSetupRegSaverSet(GatilhoSetupReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<GatilhoSetupReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("campanhas_gatilhos", "gatilhoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("campanhaid", o.CampanhaID, BDDataTypes.INT);
            SP.Campos.Adicionar("etapaid", o.EtapaID, BDDataTypes.STRING);
            SP.Campos.Adicionar("gatilho_setup", o.JSetup, BDDataTypes.STRING);

            return SP;


        }

        #endregion
    }
}
