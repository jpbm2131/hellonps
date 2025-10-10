using ANPS.Shared.DTOs.Identidades;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Identidades.Fillers
{
    internal class OperadorRegFiller : DataFiller<OperadorReg>
    {
        public OperadorRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public OperadorRegFiller(DataPackSource DataPackSource, OperadorReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<OperadorReg>

        protected override void Popular(OperadorReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("operadorid");
            O.Nome = Dados.ObterDataString("nome");
        }

        #endregion
    }
}
