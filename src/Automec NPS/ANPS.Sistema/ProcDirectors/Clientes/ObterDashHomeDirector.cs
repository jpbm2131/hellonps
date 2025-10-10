using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Sistema.ProcDirectors.Clientes.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Clientes
{
    internal class ObterDashHomeDirector : DirectorBase<ObterDashHomeProc, ResultSet>
    {
        private int _ClienteID;

        public ObterDashHomeDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterDashHomeProc,Resultse>

        protected override ObterDashHomeProc InstanciarProcessador()
        {
            return new ObterDashHomeProc(Sistema, _ClienteID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.InicarConexaoDeLote();
            //Proc.Transacionar();


            await Proc.ObterDadosDisparos().IgnoreCtx();
            await Proc.ObterNPSGlobal().IgnoreCtx();
            await Proc.ObterLongoDoTempo().IgnoreCtx();
            await Proc.ObterCampanhasOutliers().IgnoreCtx();


            return await Proc.ObterResultadoAsync();

        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> ObterDadosDeDashboard(int ClienteID)
        {
            _ClienteID = ClienteID;
            return ProcessarInterno();
        }
    }
}
