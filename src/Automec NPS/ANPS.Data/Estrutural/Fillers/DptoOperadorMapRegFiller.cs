using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Estrutural.Fillers
{
    internal class DptoOperadorMapRegFiller : DataFiller<DptoOperadorMapReg>
    {
        public DptoOperadorMapRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public DptoOperadorMapRegFiller(DataPackSource DataPackSource, DptoOperadorMapReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<DptoOperadorMapReg>

        protected override void Popular(DptoOperadorMapReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("registroid");
            O.DepartamentoID = Dados.ObterDataInt("departamentoid");
            O.OperadorID = Dados.ObterDataInt("operadorid");
            O.EhGestor = Dados.ObterDataBol("ehgestor");
        }

        #endregion
    }
}
