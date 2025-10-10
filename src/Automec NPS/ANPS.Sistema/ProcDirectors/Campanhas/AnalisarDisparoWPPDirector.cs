using ANPS.Lib.Bases;
using Microsoft.AspNetCore.Http;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class AnalisarDisparoWPPDirector : DirectorBase<AnalisarDisparoWPPProc, ResultSet>
    {
        private int _ClienteID;
        private IFormFile _ArquivoDados;
        private string _TemplateID;
        private string _TipoArquivo;

        public AnalisarDisparoWPPDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<AnalisarDisparoWPPProc,ResultSet>

        protected override AnalisarDisparoWPPProc InstanciarProcessador()
        {
            return new AnalisarDisparoWPPProc(Sistema, _ClienteID, _ArquivoDados, _TipoArquivo, _TemplateID);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {
            await Proc.CarregarTemplate();
            await Proc.ParserArquivoDeDados();

            Proc.ValidarDadosPeloTemplate();
            Proc.RemoverDuplicidades();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> AnalisarDisparo(int ClienteID, IFormFile ArquivoDados, string TipoArquivo, string TemplateID)
        {

            _ClienteID = ClienteID;
            _ArquivoDados = ArquivoDados;
            _TipoArquivo = TipoArquivo;
            _TemplateID = TemplateID;

            return this.ProcessarInterno();

        }
    }
}
