using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterCampanhasDirector : DirectorBase<ObterCampanhasProc, ResultSet>
    {
        private int _ClienteID;
        private int _UsuarioID;

        public ObterCampanhasDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterCampanhasProc,ResultSet>

        protected override ObterCampanhasProc InstanciarProcessador()
        {
            return new ObterCampanhasProc(Sistema, _ClienteID, _UsuarioID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {
            using var CN = DServices.InicarConexaoDeLote();

            await Proc.ObterUsuario().IgnoreCtx();
            await Proc.ObterDptosDoUsuario().IgnoreCtx();
            await Proc.ObterCampanhas().IgnoreCtx();
            await Proc.ObterNPS().IgnoreCtx();
            await Proc.ObterDisparos().IgnoreCtx();
            await Proc.ObterAberturas().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();
        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> ObterCampanhas(int ClienteID, int UsuarioID)
        {
            _ClienteID = ClienteID;
            _UsuarioID = UsuarioID;

            return ProcessarInterno();
        }
    }
}
