using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;
using SessoesCache = ANPS.Sistema.Sessao.SessoesCache;

namespace ANPS.Sistema.ProcDirectors.Auth
{
    internal class SeletorClienteDirector : DirectorBase<SeletorClienteProc, Sessao.Sessao>
    {
        private readonly SessoesCache _SessoesCache;
        private Sessao.Sessao _CurSessao;
        private int _ClienteID;

        public SeletorClienteDirector(Sistema Sistema, SessoesCache SessoesCache) : base(Sistema)
        {
            _SessoesCache = SessoesCache;
        }

        #region Overrides of DirectorBase<SeletorClienteProc,Sessao>

        protected override SeletorClienteProc InstanciarProcessador()
        {
            return new SeletorClienteProc(Sistema, _SessoesCache, _CurSessao, _ClienteID);
        }

        protected override async Task<RetornoDeOperacao<Sessao.Sessao>> Execute()
        {
            await Proc.CarregarAssociacoes().IgnoreCtx();

            Proc.ProcessarAssociacao();
            Proc.GerarToken();

            await Proc.ConstruirSessao().IgnoreCtx();
            await Proc.RevogarSessaoAnterior().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        #endregion

        public Task<RetornoDeOperacao<Sessao.Sessao>> AlterarClienteAcesso(Sessao.Sessao CurSessao, int ClienteID)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ClienteID);

            _CurSessao = CurSessao;
            _ClienteID = ClienteID;

            return ProcessarInterno();
        }
    }

}
