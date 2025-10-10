using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterCampanhaDirector : DirectorBase<ObterCampanhaProc, ResultSet>
    {
        private int _CampanhaID;
        private int _ClienteID;

        public ObterCampanhaDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterCampanhaProc,ResultSet>

        protected override ObterCampanhaProc InstanciarProcessador()
        {
            return new ObterCampanhaProc(Sistema, _CampanhaID, _ClienteID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.InicarConexaoDeLote();

            await Proc.ObterCampanha().IgnoreCtx();
            await Proc.ObterDepartamento().IgnoreCtx();
            Proc.ValidarCampanha();
            await Proc.ObterPesquisa().IgnoreCtx();
            await Proc.ObterDisparos().IgnoreCtx();

            Proc.CarregarEtapasParaGatilhos();
            await Proc.MontarGatilhos().IgnoreCtx();

            await Proc.CarregarUsuariosParaGatilhos().IgnoreCtx();
            await Proc.ObterGraphData().IgnoreCtx();

            return await Proc.ObterResultadoAsync().IgnoreCtx();

        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> ObterCampanha(int CampanhaID, int ClienteID)
        {
            _CampanhaID = CampanhaID;
            _ClienteID = ClienteID;

            return ProcessarInterno();
        }
    }
}
