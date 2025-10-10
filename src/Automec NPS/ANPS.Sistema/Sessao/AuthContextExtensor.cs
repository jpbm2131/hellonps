using Pnukee.Auth;
using Pnukee.Auth.Permissoes;
using Pnukee.Auth.Sessao;
using Pnukee.Auth.Tokenizacao;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Sessao
{
    internal class AuthContextExtensor : IAuthContextExtensor
    {
        private readonly Sistema _Sistema;
        private readonly SessoesCache _SessoesCache;

        public AuthContextExtensor(Sistema Sistema, SessoesCache SessoesCache)
        {
            _Sistema = Sistema;
            _SessoesCache = SessoesCache;
        }

        #region Implementation of IAuthContextExtensor

        public IPermissao[] ObterTodasAsPermissoes()
        {
            return PermissoesCache.ObterOuInstanciar(_Sistema.DataServices.Auth.ObterPermissoesDoSistema).ObterTodasAsPermissoes();
        }

        public Task<RetornoDeOperacao<ISessaoData>> ObterSessaoInfo(string SessaoID, int UsuarioID, int? ClienteID)
        {
            return _SessoesCache.ObterSessaoData(SessaoID, UsuarioID, ClienteID);

        }

        public Task<RetornoDeOperacao<ISessao>> CriarSessao(IToken Token, ISessaoData SessaoDataInfo)
        {
            return Task.FromResult(Sessao.CriarDoToken(Token, (SessaoDataInfo)SessaoDataInfo).To<ISessao>());
        }

        public KeyValuePair<string, string>[] ObterClaimsDaSessao(ISessao SessaoRetRetorno) => null;

        #endregion

    }

}
