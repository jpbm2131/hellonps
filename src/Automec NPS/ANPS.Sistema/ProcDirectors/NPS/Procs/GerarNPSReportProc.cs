using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.NPS;
using ANPS.Shared.DTOs.Pesquisas;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Sistema.ProcDirectors.NPS.Procs
{
    internal class GerarNPSReportProc : DirectorProcessadorBase<GerarNPSReportProc.SkeletonObj, ResultSet>
    {
        private readonly int _NPSID;
        private readonly int _ClienteID;
        private readonly int _UsuarioID;

        internal class SkeletonObj : SkeletonBase
        {
            public SessaoNPSReg Sessao { get; set; }
            public EnvioReg Envio { get; set; }
            public CampanhaReg Campanha { get; set; }
            public PesquisaReg Pesquisa { get; set; }

        }

        public GerarNPSReportProc(Sistema Sistema, int NPSID, int ClienteID, int UsuarioID) : base(Sistema, new SkeletonObj())
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(UsuarioID);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ClienteID);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(NPSID);

            _NPSID = NPSID;
            _ClienteID = ClienteID;
            _UsuarioID = UsuarioID;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {

            var Ret = new ResultSet();

            var C = Skeleton.Campanha;

            Ret.Adicionar("Campanha", new
            {
                C.RegistroID,
                C.Nome,
            });

            var E = Skeleton.Envio;
            Ret.Adicionar("Envio", new
            {
                E.DisparadoEm,
                E.UltimaAbertura,
                E.ConcluidoEm,
                E.Status
            });

            var P = Skeleton.Pesquisa;
            var Logo = P.Logo.SafeAny() ? Convert.ToBase64String(P.Logo) : null;

            Ret.Adicionar("Pesquisa", new
            {
                P.Nome,
                P.TextoRodape,
                Logo = Logo,
                P.LogoMime
            });

            Ret.Adicionar("Respostas", JArray.Parse(Skeleton.Sessao.JsonRespostas).Select(X => new
            {
                Nome = X.Value<string>("Nome"),
                Tipo = (TiposDeEtapas)X.Value<int>("Tipo"),
                Texto = X.Value<string>("Texto"),
                EtapaNumero = X.Value<int>("EtapaNumero"),
                StrResposta = X.Value<string>("StrResposta")
            }).ToArray());

            Ret.Adicionar("IndiceNPS", new
            {
                Calculado = Skeleton.Sessao.Finalizada,
                Valor = Skeleton.Sessao.IndiceNPS
            });

            return new RetornoDeOperacao<ResultSet>(Ret);

        }

        #endregion

        public async Task CarregarSessaoNPS()
        {

            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarSessaoNPS));

            Skeleton.Sessao = await DServices.NPS.ObterSessaoNPS(_NPSID, false).IgnoreCtx();
            if (Skeleton.Sessao is null) SetErro(new NotFoundException("NPS não encontrado"));

        }

        public async Task CarregarEnvio()
        {

            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarEnvio));
            CheckExec(nameof(CarregarSessaoNPS));

            Skeleton.Envio = await DServices.NPS.ObterEnvioDeConvite(Skeleton.Sessao.EnvioID).IgnoreCtx();
            if (Skeleton.Envio.Status is not (StatusDeEnvio.PARCIALMENTE_RESPONDIDO or StatusDeEnvio.TOTALMENTE_RESPONDIDO))
                SetErro(new InvalidOperationException("Ainda não houve respostas para esse NPS"));

        }

        public async Task ValidarAcesso()
        {

            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarAcesso));
            CheckExec(nameof(CarregarSessaoNPS));

            var ClienteID = await DServices.Campanhas.ObterClienteIDDaCampanha(Skeleton.Sessao.CampanhaID);
            if (!ClienteID.Equals(_ClienteID))
                SetErro(new NotFoundException("NPS não encontrado"), "O NPS não pertence ao clienteid da sessão");

        }

        public async Task CarregarCampanha()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarCampanha));
            CheckExec(nameof(CarregarSessaoNPS));

            Skeleton.Campanha = await DServices.Campanhas.ObterCampanha(Skeleton.Sessao.CampanhaID).IgnoreCtx();
        }

        public async Task CarregarPesquisa()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarPesquisa));
            CheckExec(nameof(CarregarSessaoNPS));

            Skeleton.Pesquisa = await DServices.Pesquisas.ObterPesquisa(Skeleton.Sessao.PesquisaID).IgnoreCtx();
        }
    }
}
