using ANPS.Lib.Bases;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class CriarDisparoWPPDirector : DirectorBase<CriarDisparoWPPProc, ResultSet>
    {
        private int _SessaoID;
        private int _OperadorID;
        private string[] _Dados;
        private int _CampanhaID;
        private string _TemplateID;
        private DateTime _Agendamento;



        public CriarDisparoWPPDirector(Sistema Sistema) : base(Sistema)
        {

        }

        #region Overrides of DirectorBase<CriarDisparoWPPProc,ResultSet>

        protected override CriarDisparoWPPProc InstanciarProcessador()
        {
            return new CriarDisparoWPPProc(Sistema, _SessaoID, _OperadorID, _Dados, _CampanhaID, _TemplateID, _Agendamento);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            Proc.Transacionar();

            await Proc.ValidarCampanha();
            await Proc.CriarDisparo();
            await Proc.CriarEnviosDoDisparo();

            await Proc.NotificarEmissor();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();
        }

        #endregion

        public Task<RetornoDeOperacao<ResultSet>> CriarDisparos(int SessaoID, int OperadorID, string[] Dados, int CampanhaID, string TemplateID, DateTime Agendamento)
        {
            _SessaoID = SessaoID;
            _OperadorID = OperadorID;
            _Dados = Dados;
            _CampanhaID = CampanhaID;
            _TemplateID = TemplateID;
            _Agendamento = Agendamento;

            return this.ProcessarInterno();

        }
    }
}
