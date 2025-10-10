using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Estrutural.Fillers
{
    public class EstabelecimentoRegFiller : DataFiller<EstabelecimentoReg>
    {
        public EstabelecimentoRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public EstabelecimentoRegFiller(DataPackSource DataPackSource, EstabelecimentoReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<EstabelecimentoReg>

        protected override void Popular(EstabelecimentoReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("estabelecimentoid");
            O.Nome = Dados.ObterDataString("nome");
            O.ClienteID = Dados.ObterDataInt("clienteid");
        }

        #endregion
    }
}
