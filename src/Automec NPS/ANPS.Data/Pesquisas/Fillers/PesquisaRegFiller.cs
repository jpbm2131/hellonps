using ANPS.Shared.DTOs.Pesquisas;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Pesquisas.Fillers
{
    public class PesquisaRegFiller : DataFiller<PesquisaReg>
    {
        public PesquisaRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public PesquisaRegFiller(DataPackSource DataPackSource, PesquisaReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<PesquisaReg>

        protected override void Popular(PesquisaReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("pesquisaid");
            O.ClienteID = Dados.ObterDataInt("clienteid");
            O.Nome = Dados.ObterDataString("nome");
            O.Criacao = Dados.ObterDataDate("criacao");
            O.UltimaRevisao = Dados.ObterDataDate("ultimarevisao");
            O.UltimaRevisao = Dados.ObterDataDate("ultimarevisao");
            O.RevisaoOperadorID = Dados.ObterDataInt("revisao_operadorid");
            O.Arquivada = Dados.ObterDataBol("arquivada");
            O.Descricao = Dados.ObterDataString("descricao");
            O.JsonEtapas = Dados.ObterDataString("etapas");
            O.Logo = Dados.ObterDataBin("logo");
            O.LogoMime = Dados.ObterDataString("logo_mime");
            O.TextoRodape = Dados.ObterDataString("texto_rodape");
            O.CriacaoOperadorID = Dados.ObterDataInt("criacao_operadorid");
        }

        #endregion
    }
}
