using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Sistema.ProcDirectors.Identidades.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades
{
    internal class ResetSenhaDirector : DirectorBase<ResetSenhaProc, ResultSet>
    {
        private int _OperadorID;
        private int _SolicitanteID;
        private int _ClienteID;

        public ResetSenhaDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<RestSenhaProc,ResultSet>

        protected override ResetSenhaProc InstanciarProcessador()
        {
            return new ResetSenhaProc(Sistema, _OperadorID, _SolicitanteID, _ClienteID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.InicarConexaoDeLote();
            Proc.Transacionar();

            await Proc.ValidarSolicitante().IgnoreCtx();
            await Proc.CarregarOperador().IgnoreCtx();
            await Proc.AlterarSenha().IgnoreCtx();
            await Proc.EnviarEmail().IgnoreCtx();

            //ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        #endregion


        public Task<RetornoDeOperacao<ResultSet>> ResetSenha(int OperadorID, int SolicitanteID, int ClienteID)
        {
            _OperadorID = OperadorID;
            _SolicitanteID = SolicitanteID;
            _ClienteID = ClienteID;

            return ProcessarInterno();
        }
    }
}
