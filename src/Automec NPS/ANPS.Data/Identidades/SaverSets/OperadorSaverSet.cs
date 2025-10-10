using ANPS.Shared.DTOs.Identidades;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Identidades.SaverSets
{
    internal class OperadorSaverSet : SaverSet<OperadorReg>
    {
        public OperadorSaverSet(OperadorReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<OperadorReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {
            var SP = CriarSaverPackInfo("operadores", "operadorid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("nome", o.Nome, BDDataTypes.STRING);

            return SP;
        }

        #endregion
    }
}
