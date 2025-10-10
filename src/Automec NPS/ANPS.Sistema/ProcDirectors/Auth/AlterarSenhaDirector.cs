using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Sistema.ProcDirectors.Auth.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Auth
{
    internal class AlterarSenhaDirector : DirectorBase<AlterarSenhaProc, ResultSet>
    {
        private int _OperadorID;
        private string _Senha;
        private string _ConfSenha;
        private string _CurrentToken;

        public AlterarSenhaDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<SenhaProc,ResultSet>

        protected override AlterarSenhaProc InstanciarProcessador()
        {
            return new AlterarSenhaProc(Sistema, _OperadorID, _Senha, _ConfSenha, _CurrentToken);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.InicarConexaoDeLote();
            //Proc.Transacionar();

            await Proc.CarregarOperador().IgnoreCtx();
            Proc.ValidarRequisitos();
            await Proc.AlterarSenha().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> AlterarSenha(int OperadorID, string Senha, string ConfSenha, string CurrentToken)
        {
            _OperadorID = OperadorID;
            _Senha = Senha;
            _ConfSenha = ConfSenha;
            _CurrentToken = CurrentToken;

            return ProcessarInterno();
        }
    }
}
