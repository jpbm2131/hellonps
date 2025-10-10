using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Sistema.ProcDirectors.NPS.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.NPS
{
    internal class GerarNPSReportDirector : DirectorBase<GerarNPSReportProc, ResultSet>
    {
        private int _NPSID;
        private int _ClienteID;
        private int _UsuarioID;

        public GerarNPSReportDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<GerarNPSReportProc,ResultSet>

        protected override GerarNPSReportProc InstanciarProcessador()
        {
            return new GerarNPSReportProc(Sistema, _NPSID, _ClienteID, _UsuarioID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.IniciarConexaoDeLote();

            await Proc.CarregarSessaoNPS().IgnoreCtx();
            await Proc.CarregarEnvio().IgnoreCtx();
            await Proc.CarregarCampanha().IgnoreCtx();
            await Proc.CarregarPesquisa().IgnoreCtx();
            await Proc.ValidarAcesso().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

            //return Proc.ObterResultadoAsync();

        }

        public Task<RetornoDeOperacao<ResultSet>> CriarReport(int NPSID, int ClienteID, int UsuarioID)
        {
            _NPSID = NPSID;
            _ClienteID = ClienteID;
            _UsuarioID = UsuarioID;
            return ProcessarInterno();
        }

        #endregion


    }
}
