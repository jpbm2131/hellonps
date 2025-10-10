using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Estrutural
{
    internal class ObterDptoDirector : DirectorBase<ObterDptoProc, ResultSet>
    {
        private int _ClienteID;
        private int _DepartamentoID;

        public ObterDptoDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterDptoProc,ResultSet>

        protected override ObterDptoProc InstanciarProcessador()
        {
            return new ObterDptoProc(Sistema, _ClienteID, _DepartamentoID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.InicarConexaoDeLote();

            await Proc.ObterDepartamentoReg().IgnoreCtx();
            await Proc.ConfirmarCliente().IgnoreCtx();
            await Proc.ObterTodosOsOperadores().IgnoreCtx();
            await Proc.CarregarMapeamentoOperadores().IgnoreCtx();
            await Proc.CarregarUltimasCampanhas().IgnoreCtx();

            Proc.MapearOperadores();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> ObterDepartamento(int ClienteID, int DepartamentoID)
        {
            _ClienteID = ClienteID;
            _DepartamentoID = DepartamentoID;

            return ProcessarInterno();

        }
    }
}
