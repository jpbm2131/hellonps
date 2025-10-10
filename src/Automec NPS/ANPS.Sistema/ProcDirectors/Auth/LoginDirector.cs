using ANPS.Lib.Extensoes;
using ANPS.Sistema.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Auth
{
    internal class LoginDirector : DirectorBase<LoginProc, Sessao.Sessao>
    {
        private readonly SessoesCache _SessoesCache;
        private string _Usuario;
        private string _Senha;


        public LoginDirector(Sistema Sistema, SessoesCache SessoesCache) : base(Sistema)
        {
            _SessoesCache = SessoesCache;
        }

        #region Overrides of DirectorBase<LoginProc,IResultSet>

        protected override LoginProc InstanciarProcessador()
        {
            return new LoginProc(Sistema, _SessoesCache, _Usuario, _Senha);
        }

        protected override async Task<RetornoDeOperacao<Sessao.Sessao>> Execute()
        {
            using var CN = DServices.InicarConexaoDeLote();

            Proc.ValidarCredenciais();
            await Proc.ObterOperadorPeloUsername().IgnoreCtx();
            Proc.AutenticarCredenciais();
            Proc.ChecarRestricoes();
            await Proc.ProcessarAssociacao().IgnoreCtx();
            Proc.GerarToken();
            await Proc.ConstruirSessao().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();
        }

        #endregion

        public async Task<RetornoDeOperacao<Sessao.Sessao>> EfetuarLogin(string Usuario, string Senha)
        {
            _Usuario = Usuario;
            _Senha = Senha;

            return await this.ProcessarInterno();
        }
    }

}
