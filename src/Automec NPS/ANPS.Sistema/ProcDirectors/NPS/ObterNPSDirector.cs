using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.NPS
{
    internal class ObterNPSInfoDirector : DirectorBase<ObterNPSInfoProc, ResultSet>
    {
        private int _PesquisaID;

        public ObterNPSInfoDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterNPSInfoProc,ResultSet>

        protected override ObterNPSInfoProc InstanciarProcessador()
        {
            return new ObterNPSInfoProc(Sistema, _PesquisaID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {
            using var CN = DServices.IniciarConexaoDeLote();

            await Proc.CarregarConvite().IgnoreCtx();
            await Proc.CarregarCampanha().IgnoreCtx();
            await Proc.CarregarPesquisa().IgnoreCtx();
            Proc.GerarPesquisaUI();
            await Proc.SetarAbertura().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> ObterNPSInfo(int PesquisaID)
        {
            _PesquisaID = PesquisaID;
            return ProcessarInterno();

        }
    }
}
