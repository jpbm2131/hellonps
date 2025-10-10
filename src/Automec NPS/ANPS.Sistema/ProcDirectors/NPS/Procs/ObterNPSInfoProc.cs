using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Pesquisas;
using ANPS.UIBuilder;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Sistema.ProcDirectors.NPS
{
    internal class ObterNPSInfoProc : DirectorProcessadorBase<ObterNPSInfoProc.SkeletonObj, ResultSet>
    {
        private readonly int _EnvioID;

        internal class SkeletonObj : SkeletonBase
        {
            public EnvioReg Envio { get; set; }
            public CampanhaReg Campanha { get; set; }
            public PesquisaReg Pesquisa { get; set; }
            public string PesquisaHtml { get; set; }
        }

        public ObterNPSInfoProc(Sistema Sistema, int EnvioID) : base(Sistema, new SkeletonObj())
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(EnvioID);
            _EnvioID = EnvioID;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            var Ret = new ResultSet();

            var Logo = (Skeleton.Pesquisa.Logo.SafeAny()) ? Convert.ToBase64String(Skeleton.Pesquisa.Logo) : null;

            Ret.Adicionar("Pesquisa", new
            {
                PID = Skeleton.Pesquisa.RegistroID,
                Logo,
                Skeleton.Pesquisa.LogoMime,
                Skeleton.Pesquisa.TextoRodape
            });

            Ret.Adicionar("HtmlEtapas", Skeleton.PesquisaHtml);

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        #endregion

        public async Task CarregarConvite()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarConvite));

            Skeleton.Envio = await DServices.NPS.ObterEnvioDeConvite(_EnvioID);
            if (Skeleton.Envio is null) SetErro(new NotFoundException("Pesquisa não encontrada"), "Não foi encontrado envio pelo ID fornecido");
            if (Skeleton.Envio.Status == StatusDeEnvio.TOTALMENTE_RESPONDIDO) SetErro(new APPException("Pesquisa finalizada", HttpStatus: 400, ErroCode: 4000));
        }

        public async Task CarregarCampanha()
        {

            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarCampanha));
            CheckExec(nameof(CarregarConvite));

            Skeleton.Campanha = await DServices.Campanhas.ObterCampanhaPeloDisparo(Skeleton.Envio.DisparoID).IgnoreCtx();

        }

        public async Task CarregarPesquisa()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarPesquisa));
            CheckExec(nameof(CarregarCampanha));

            Skeleton.Pesquisa = await DServices.Pesquisas.ObterPesquisa(Skeleton.Campanha.PesquisaID).IgnoreCtx();

        }

        public void GerarPesquisaUI()
        {

            if (!Skeleton.EhValido) return;
            SetExec(nameof(GerarPesquisaUI));
            CheckExec(nameof(CarregarPesquisa));

            Skeleton.PesquisaHtml = PesquisaComposer.Criar(JArray.Parse(Skeleton.Pesquisa.JsonEtapas)).Retorno;

        }

        public async Task SetarAbertura()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(SetarAbertura));
            CheckExec(nameof(CarregarConvite));

            await DServices.NPS.SetarAbertura(Skeleton.Envio.RegistroID);

        }
    }
}
