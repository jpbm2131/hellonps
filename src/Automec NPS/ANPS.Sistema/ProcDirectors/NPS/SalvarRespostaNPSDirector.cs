using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.NPS;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.NPS
{
    internal class SalvarRespostaNPSDirector : DirectorBase<SalvarRespostaNPSProc, bool>
    {
        private Resposta _Resposta;

        public SalvarRespostaNPSDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<SalvarRespostaProc,bool>

        protected override SalvarRespostaNPSProc InstanciarProcessador()
        {
            return new SalvarRespostaNPSProc(Sistema, _Resposta);
        }

        protected override async Task<RetornoDeOperacao<bool>> Execute()
        {

            Proc.Transacionar();

            await Proc.ObterSessaoNPS().IgnoreCtx();
            await Proc.CarregarPesquisa().IgnoreCtx();
            await Proc.SalvarResposta().IgnoreCtx();
            await Proc.AtualizarContadoresDisparos().IgnoreCtx();
            await Proc.AtualizarEnvio().IgnoreCtx();
            await Proc.CalcularNPS().IgnoreCtx();
            await Proc.ProcessarGatilhos().IgnoreCtx();

            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();

            //return Proc.ObterResultadoAsync();

        }


        #endregion

        public Task<RetornoDeOperacao<bool>> SalvarRespostaNPS(Resposta Resposta)
        {
            _Resposta = Resposta;
            return ProcessarInterno();
        }
    }
}
