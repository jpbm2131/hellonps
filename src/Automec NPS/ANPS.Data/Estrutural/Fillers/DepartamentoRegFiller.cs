using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Estrutural.Fillers
{
    internal class DepartamentoRegFiller : DataFiller<DepartamentoReg>
    {
        public DepartamentoRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public DepartamentoRegFiller(DataPackSource DataPackSource, DepartamentoReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<DepartamentoReg>

        protected override void Popular(DepartamentoReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("departamentoid");
            O.EstabelecimentoID = Dados.ObterDataInt("estabelecimentoid");
            O.Nome = Dados.ObterDataString("nome");
            O.Ativo = Dados.ObterDataBol("ativo");
        }

        #endregion
    }
}
