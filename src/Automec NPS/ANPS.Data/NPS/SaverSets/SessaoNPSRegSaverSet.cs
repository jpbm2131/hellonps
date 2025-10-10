using ANPS.Shared.DTOs.NPS;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.NPS.SaverSets
{
    internal class SessaoNPSRegSaverSet : SaverSet<SessaoNPSReg>
    {
        public SessaoNPSRegSaverSet(SessaoNPSReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<SessaoNPSReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("nps_sessoes", "sessaoid");

            var o = this.OrigemDeDados;

            //As propriededase de IDs não são atualizados por aqui pois são imutáveis
            //E criadas na inserção do registro.
            SP.Campos.Adicionar("respostas", o.JsonRespostas, BDDataTypes.STRING);

            return SP;


        }

        #endregion
    }
}
