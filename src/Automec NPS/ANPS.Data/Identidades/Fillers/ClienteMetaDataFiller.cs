using ANPS.Shared.DTOs.Identidades;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Identidades.Fillers
{
    internal class ClienteMetaDataFiller : DataFiller<ClienteMetaData>
    {
        public ClienteMetaDataFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ClienteMetaDataFiller(DataPackSource DataPackSource, ClienteMetaData Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<ClienteMetaData>

        protected override void Popular(ClienteMetaData O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("clienteid");
            O.Nome = Dados.ObterDataString("nome");
            O.Alias = Dados.ObterDataString("alias");
            O.Bloqueado = Dados.ObterDataBol("bloqueado");
            O.Cadastro = Dados.ObterDataDate("cadastro");
            O.OmniToken = Dados.ObterDataString("omni_token");
        }

        #endregion
    }
}
