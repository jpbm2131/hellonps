using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    public static class SimulacaoComposer
    {
        public static RetornoDeOperacao<string> CriarSimulacao(JArray JEtapas)
        {
            var SB = new StringBuilder();

            var IDx = 0;
            foreach (JToken JEtapa in JEtapas)
            {
                IDx++;

                var CompRet = ComposersChainManager.ObterFlowComposer(JEtapa);
                if (!CompRet) return CompRet.To<string>();

                var CssEtapa = IDx == 1 ? "active" : "d-none";
                var Tipo = JEtapa.Value<string>("tipo") ?? JEtapa.Value<string>("Tipo");

                SB.AppendLine($"""<div class="nps-etapa js-nps-etapa {CssEtapa}" data-etapa-tipo="{Tipo}" data-etapa-num="{IDx}">""");

                SB.AppendLine(CompRet.Retorno.CriarHtmlDaEtapa(IDx, (JObject)JEtapa));
                SB.Append(CriarBotoesEtapa(JEtapa, IDx == 1, IDx == JEtapas.Count));

                SB.AppendLine("</div>");

            }

            return new RetornoDeOperacao<string>(SB.ToString());

        }


        private static string CriarBotoesEtapa(JToken JEtapa, bool EhPrimeiro, bool EhUltimo)
        {
            var Requerido = JEtapa["requerida"] is not null && JEtapa.Value<bool>("requerida");

            if (EhPrimeiro && EhUltimo && Requerido) return ResToString(Properties.Resources.BotoesFim_Req);
            if (EhPrimeiro && EhUltimo) return ResToString(Properties.Resources.BotoesFim);

            if (EhUltimo && Requerido) return ResToString(Properties.Resources.BotoesPrevFim_Req);
            if (EhUltimo) return ResToString(Properties.Resources.BotoesPrevFim);

            if (EhPrimeiro && Requerido) return ResToString(Properties.Resources.BotoesProx_req);
            if (EhPrimeiro) return ResToString(Properties.Resources.BotoesProx);

            if (Requerido) return ResToString(Properties.Resources.BotoesPrevProx_Req);

            return ResToString(Properties.Resources.BotoesPrevProx);

        }

        private static string ResToString(byte[] Dados) => Encoding.UTF8.GetString(Dados);


    }
}
