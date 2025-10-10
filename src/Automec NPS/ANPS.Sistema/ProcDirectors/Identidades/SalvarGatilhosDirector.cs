using ANPS.Lib.Extensoes;
using ANPS.Sistema.ProcDirectors.Identidades.Procs;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades
{
    internal class SalvarGatilhosDirector : DirectorBase<SalvarGatilhosProc, bool>
    {
        private int _CampanhaID;
        private int _ClienteID;
        private JToken _JGatilhos;

        public SalvarGatilhosDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<SalvarGatilhosProc,bool>

        protected override SalvarGatilhosProc InstanciarProcessador()
        {
            return new SalvarGatilhosProc(Sistema, _CampanhaID, _ClienteID, _JGatilhos);
        }

        protected override async Task<RetornoDeOperacao<bool>> Execute()
        {

            //using var CN = DServices.IniciarConexaoDeLote();
            Proc.Transacionar(); //O controle é feito automaticamente

            await Proc.ValidarCliente().IgnoreCtx();
            await Proc.CarregarGatilhos().IgnoreCtx();
            await Proc.CarregarPesquisa().IgnoreCtx();
            await Proc.LimparGatilhosOrfaos().IgnoreCtx();
            await Proc.SalvarGatilhos().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

            //return Proc.ObterResultadoAsync();

        }

        #endregion

        public Task<RetornoDeOperacao<bool>> SalvarGatilhos(int CampanhaID, int ClienteID, JToken JGatilhos)
        {
            _CampanhaID = CampanhaID;
            _ClienteID = ClienteID;
            _JGatilhos = JGatilhos;

            return ProcessarInterno();
        }
    }
}
