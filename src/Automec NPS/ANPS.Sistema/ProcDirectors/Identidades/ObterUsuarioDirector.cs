using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Sistema.ProcDirectors.Identidades.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades
{
    internal class ObterUsuarioDirector : DirectorBase<ObterUsuarioProc, ResultSet>
    {
        private int _ClienteID;
        private int _OperadorID;

        public ObterUsuarioDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterUsuarioProc,ResultSet>

        protected override ObterUsuarioProc InstanciarProcessador()
        {
            return new ObterUsuarioProc(Sistema, _ClienteID, _OperadorID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.IniciarConexaoDeLote();

            await Proc.ObterOperador().IgnoreCtx();
            await Proc.ObterContaDeOperador().IgnoreCtx();
            await Proc.ObterAssociacao().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

            //return Proc.ObterResultadoAsync();

        }

        public Task<RetornoDeOperacao<ResultSet>> ObterUsuario(int ClienteID, int OperadorID)
        {
            _ClienteID = ClienteID;
            _OperadorID = OperadorID;
            return ProcessarInterno();
        }

        #endregion
    }
}
