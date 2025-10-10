using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Auth.Fillers
{
    internal class ContaDeOperadorFiller : DataFiller<ContaDeOperadorReg>
    {
        public ContaDeOperadorFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ContaDeOperadorFiller(DataPackSource DataPackSource, ContaDeOperadorReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<ContaDeOperadorReg>

        protected override void Popular(ContaDeOperadorReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("operadorid");
            O.Nome = Dados.ObterDataString("nome");
            O.Username = Dados.ObterDataString("username");
            O.Senha = Dados.ObterDataString("senha");
            O.Bloqueado = Dados.ObterDataBol("bloqueado");
            O.AuthFlags = (AutenticacaoFlags)Dados.ObterDataInt("authflags");
            O.UltimoAcesso = Dados.ObterDataNullDate("ultimologin");
        }

        #endregion
    }

}
