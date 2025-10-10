using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Estrutural.SaverSets
{
    internal class DepartamentSaverSet : SaverSet<DepartamentoReg>
    {
        public DepartamentSaverSet(DepartamentoReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<DepartamentoReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("departamentos", "departamentoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("estabelecimentoid", o.EstabelecimentoID, BDDataTypes.INT);
            SP.Campos.Adicionar("nome", o.Nome, BDDataTypes.STRING, 100);
            SP.Campos.Adicionar("ativo", o.Ativo, BDDataTypes.BOOLEAN);

            return SP;


        }

        #endregion
    }
}
