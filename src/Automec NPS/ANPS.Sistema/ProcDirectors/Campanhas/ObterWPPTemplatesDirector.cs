using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterWPPTemplatesDirector : DirectorBase<ObterWPPTemplatesProc, TemplateWPP[]>
    {
        private int _ClienteID;
        private bool _IgnorarCache;

        public ObterWPPTemplatesDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<ObterWPPTemplatesProc,ResultSet>

        protected override ObterWPPTemplatesProc InstanciarProcessador()
        {
            return new ObterWPPTemplatesProc(Sistema, _ClienteID, _IgnorarCache);
        }

        protected override async Task<RetornoDeOperacao<TemplateWPP[]>> Execute()
        {
            await Proc.ObterTemplatesDoCache();
            await Proc.ObterDadosDoCliente();
            await Proc.ObterDaIntegracao();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();
        }

        #endregion
        public Task<RetornoDeOperacao<TemplateWPP[]>> ObterTemplates(int ClienteID, bool IgnorarCache)
        {
            _ClienteID = ClienteID;
            _IgnorarCache = IgnorarCache;

            return this.ProcessarInterno();
        }
    }
}
