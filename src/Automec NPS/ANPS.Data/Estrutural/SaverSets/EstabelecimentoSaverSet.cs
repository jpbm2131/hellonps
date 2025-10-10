using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Estrutural.SaverSets
{
    internal class EstabelecimentoSaverSet : SaverSet<EstabelecimentoReg>
    {
        public EstabelecimentoSaverSet(EstabelecimentoReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<EstabelecimentoReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("estabelecimentos", "estabelecimentoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("nome", o.Nome, BDDataTypes.STRING, 100);
            SP.Campos.Adicionar("clienteid", o.ClienteID, BDDataTypes.INT);

            return SP;


        }

        #endregion
    }
}
