using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Campanhas.Fillers
{
    internal class CampanhaRegFiller : DataFiller<CampanhaReg>
    {
        public CampanhaRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public CampanhaRegFiller(DataPackSource DataPackSource, CampanhaReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<CampanhaReg>

        protected override void Popular(CampanhaReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("campanhaid");
            O.DepartamentoID = Dados.ObterDataInt("departamentoid");
            O.Nome = Dados.ObterDataString("nome");
            O.Descricao = Dados.ObterDataString("descricao");
            O.CriadorID = Dados.ObterDataInt("criadorid");
            O.Criacao = Dados.ObterDataDate("criacao");
            O.Validade = Dados.ObterDataNullDate("validade");
            O.PesquisaID = Dados.ObterDataInt("pesquisaid");

            //O.Status = Dados.ObterEnum<StatusDeCampanha>("status");

        }

        #endregion
    }
}
