using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Identidades;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using Pnukee.Framework.Net.Web;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterWPPTemplatesProc : DirectorProcessadorBase<ObterWPPTemplatesProc.SkeletonObj, TemplateWPP[]>
    {
        private readonly int _ClienteID;
        private readonly bool _IgnorarCache;

        internal class SkeletonObj : SkeletonBase
        {
            public TemplateWPP[] Templates { get; set; }
            public ClienteMetaData ClienteData { get; set; }
        }

        public ObterWPPTemplatesProc(Sistema Sistema, int ClienteID, bool IgnorarCache) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _IgnorarCache = IgnorarCache;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<TemplateWPP[]> ObterResultadoInterno()
        {
            return new RetornoDeOperacao<TemplateWPP[]>(Skeleton.Templates);
        }

        #endregion

        public async Task ObterTemplatesDoCache()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterTemplatesDoCache));

            if (_IgnorarCache) return;
            Skeleton.Templates = await Sistema.DataServices.Campanhas.ObterTemplatesDoCache(_ClienteID).IgnoreCtx();

        }

        public async Task ObterDadosDoCliente()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterDadosDoCliente));
            CheckExec(nameof(ObterTemplatesDoCache));

            if (!_IgnorarCache && Skeleton.Templates.SafeAny()) return;

            Skeleton.ClienteData = await Sistema.DataServices.Identidades.ObterClienteMetaData(_ClienteID).IgnoreCtx();

        }

        public async Task ObterDaIntegracao()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterDaIntegracao));
            CheckExec(nameof(ObterDadosDoCliente));

            if (!_IgnorarCache && Skeleton.Templates.SafeAny()) return;

            await CarregarTemplatesDaIntegracao().IgnoreCtx();

            if (!Skeleton.EhValido) return;
            if (!Skeleton.Templates.Any())
            {
                await DServices.Campanhas.RemoverCacheTemplatesWPP(_ClienteID);
                return;
            }

            await DServices.Campanhas.SalvarTemplatesWPP(_ClienteID, Skeleton.Templates).IgnoreCtx();
        }

        private async Task CarregarTemplatesDaIntegracao()
        {

            var Url = new Uri(Sistema.Configs.Integracoes.Omnichannel.TemplatesEndpoint);
            var RI = new RequestInfo(Url);
            RI.Headers.Add("Authorization", $"token {Skeleton.ClienteData.OmniToken}");

            var RetReq = await Url.GetAsync(RI).IgnoreCtx();
            if (!RetReq)
            {
                SetErro(new InvalidOperationException("Ocorreu um erro obtendo templates da integração", RetReq.Exception));
                return;
            }

            var J = JObject.Parse(RetReq.Retorno)["data"];

            Skeleton.Templates = FiltrarTemplatesElegiveis(J.ToObject<TemplateWPP[]>());

        }

        private TemplateWPP[] FiltrarTemplatesElegiveis(TemplateWPP[] Templates)
        {
            if (!Templates.Any())
            {
                Log.Warning("Não encontrado nenhum template de WhatsApp na integração do OmniChannel");
                return [];
            }

            Log.Information("Obtidos {QuantTemplates} templates... Filtrando...", Templates.Length);

            var Ret = Templates.Where(X =>

                X.Status.Valor == 2 &&  // Somente Aprovados
                X.TemplateType is not null &&
                X.TemplateType.Equals("Text", StringComparison.OrdinalIgnoreCase) && //Somente texto
                X.Nome.StartsWith("NPS_", StringComparison.OrdinalIgnoreCase) && // Somente templates de NPS
                ConfirmarBotaoNPS(X)
            ).OrderBy(X => X.Nome).ToArray();


            if (Ret.Any())
            {
                Log.Information("Obtidos {QuantTemplates} templates válidos do OmniChannel", Ret.Length);
            }
            else
            {
                Log.Warning("Nenhum template válido foi obtido do OmniChannel");
            }

            return Ret;

        }

        private bool ConfirmarBotaoNPS(TemplateWPP TemplateWPP)
        {
            var TText = TemplateWPP.DadosTemplate.Ou(string.Empty).Trim();

            if (!TText.EndsWith("]")) return false;
            var Idx = TemplateWPP.DadosTemplate.LastIndexOf("|", StringComparison.Ordinal);
            if (Idx == -1) return false;
            Idx++;
            var Valido = TemplateWPP.DadosTemplate[Idx..];

            var LnkPrefixo = Sistema.Configs.Gerais.NPSLinkPrefixo;
            if (!LnkPrefixo.EndsWith("/")) LnkPrefixo += "/";
            return (Valido.Contains($",{LnkPrefixo}" + "{{1}}", StringComparison.InvariantCultureIgnoreCase));
        }





    }
}
