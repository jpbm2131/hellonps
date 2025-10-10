using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Estrutural.Fillers
{
    internal class OperadorDepartamentoMapRegFiller : DataFiller<OperadorDepartamentoMapReg>
    {
        public OperadorDepartamentoMapRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public OperadorDepartamentoMapRegFiller(DataPackSource DataPackSource, OperadorDepartamentoMapReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<OperadorDepartamentoMapReg>

        protected override void Popular(OperadorDepartamentoMapReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("registroid");
            O.OperadorID = Dados.ObterDataInt("operadorid");
            O.DepartamentoID = Dados.ObterDataInt("departamentoid");
            O.EhGestor = Dados.ObterDataBol("ehgestor");
        }

        #endregion
    }
}
