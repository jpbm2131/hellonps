using ANPS.Data.Campanhas.Filtros;
using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterEnviosDirector : DirectorBase<ObterEnviosProc, ResultSet>
    {
        private int _ClienteID;
        private int _Pagina;
        private FiltrosDeDisparos _Filtros;

        public ObterEnviosDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterEnviosProc,ResultSet>

        protected override ObterEnviosProc InstanciarProcessador()
        {
            return new ObterEnviosProc(Sistema, _ClienteID, _Filtros, _Pagina);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.IniciarConexaoDeLote();

            await Proc.ValidarCliente().IgnoreCtx();
            await Proc.ObterRegistros().IgnoreCtx();
            await Proc.ObterTotalDePaginas().IgnoreCtx();
            Proc.GerarLinks();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        public Task<RetornoDeOperacao<ResultSet>> ObterEnvios(int ClienteID, FiltrosDeDisparos Filtros, int Pagina, int QuantPorPaginas = 30)
        {
            _ClienteID = ClienteID;
            _Filtros = Filtros;
            _Pagina = Pagina;
            return ProcessarInterno();
        }

        #endregion
    }
}
