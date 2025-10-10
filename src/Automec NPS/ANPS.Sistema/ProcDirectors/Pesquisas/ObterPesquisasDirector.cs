using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Pesquisas
{
    internal class ObterPesquisasDirector : DirectorBase<ObterPesquisasProc, ResultSet>
    {
        private int _ClienteID;
        private bool _IncluirArquivadas;

        public ObterPesquisasDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterPesquisasProc,ResultSet>

        protected override ObterPesquisasProc InstanciarProcessador()
        {
            return new ObterPesquisasProc(this.Sistema, _ClienteID, _IncluirArquivadas);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            using var CN = DServices.InicarConexaoDeLote();

            await Proc.ObterPesquisas().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();


        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> ObterPesquisas(int ClienteID, bool IncluirArquivadas)
        {
            _ClienteID = ClienteID;
            _IncluirArquivadas = IncluirArquivadas;
            return this.ProcessarInterno();
        }
    }
}
