using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.Sessao;
using ANPS.Sistema.ProcDirectors.Identidades.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades
{
    internal class AlterarUsuarioDirector : DirectorBase<AlterarUsuarioProc, ResultSet>
    {
        private UsuarioData _UsuarioData;
        private ClassesDeAcesso _ClasseDeAcessoDaSessaoAtual;
        private int _CurrentOperadorID;

        public AlterarUsuarioDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<AlterarUsuarioProc,bool>

        protected override AlterarUsuarioProc InstanciarProcessador()
        {
            return new AlterarUsuarioProc(Sistema, _UsuarioData, _CurrentOperadorID, _ClasseDeAcessoDaSessaoAtual);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            Proc.Transacionar(); //O controle é feito automaticamente

            await Proc.ValidarDados().IgnoreCtx();
            await Proc.SalvarOperador().IgnoreCtx();
            await Proc.SalvarConta().IgnoreCtx();
            await Proc.SalvarAssociacao().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

            //return Proc.ObterResultadoAsync();

        }



        #endregion

        public Task<RetornoDeOperacao<ResultSet>> AlterarUsuario(UsuarioData UsuarioData, int CurrentOperadorID, ClassesDeAcesso ClasseDeAcessoDaSessaoAtual)
        {
            _UsuarioData = UsuarioData;
            _ClasseDeAcessoDaSessaoAtual = ClasseDeAcessoDaSessaoAtual;
            _CurrentOperadorID = CurrentOperadorID;
            return ProcessarInterno();
        }
    }
}
