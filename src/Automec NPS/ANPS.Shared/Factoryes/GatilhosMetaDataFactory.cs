using ANPS.Shared.DTOs.Campanhas;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Shared.Factoryes
{
    public class GatilhosMetaDataFactory
    {
        public static IGatilhoMetaData ConstruirMetaDataDaEtapa(JToken JEtapa)
        {
            var Tipo = (JEtapa["tipo"] ?? JEtapa["Tipo"]).Value<string>();
            var EtapaID = (JEtapa["id"] ?? JEtapa["Id"]).Value<string>();

            var TipoNormalizado = Tipo.ToLowerInvariant().RemoverAcentos();

            return TipoNormalizado switch
            {
                "classificacao" => MontarMetaClassificacao(JEtapa, Tipo, EtapaID),
                "pontuacao" => MontarMetaPontuacao(JEtapa, Tipo, EtapaID),
                "multipla escolha" => MontarMetaMultiEscolha(JEtapa, Tipo, EtapaID),
                "escolha unica" => MontarMetaEscolhaUnica(JEtapa, Tipo, EtapaID),
                "resposta longa" => MontarMetaVazia(Tipo, EtapaID),
                _ => throw new NotSupportedException("A factory não suporta esse tipo de etapa para gatilho")
            };

        }

        public static IGatilhoMetaData ConverterDoJsonDeRegistro(JToken JDataToken)
        {
            var Tipo = (JDataToken["tipo"] ?? JDataToken["Tipo"]).Value<string>();
            var TipoNormalizado = Tipo.ToLowerInvariant().RemoverAcentos();

            return TipoNormalizado switch
            {
                "classificacao" => JDataToken.ToObject<ClassificacaoGatilhoMetaData>(),
                "pontuacao" => JDataToken.ToObject<PontuacaoGatilhoMetaData>(),
                "multipla escolha" => JDataToken.ToObject<MultiplaEscolhaGatilhoMetaData>(),
                "escolha unica" => JDataToken.ToObject<EscolhaUnicaGatilhoMetaData>(),
                "resposta longa" => JDataToken.ToObject<GatilhoSemMetaData>(),
                _ => throw new NotSupportedException("A factory não suporta esse tipo de etapa para gatilho")
            };

        }

        private static GatilhoSemMetaData MontarMetaVazia(string Tipo, string EtapaID)
        {
            return new GatilhoSemMetaData(Tipo, EtapaID);
        }


        private static EscolhaUnicaGatilhoMetaData MontarMetaEscolhaUnica(JToken JEtapa, string Tipo, string EtapaID)
        {
            var Opts = JEtapa["opcoes"] ?? JEtapa["Opcoes"];
            return new EscolhaUnicaGatilhoMetaData(Tipo, EtapaID, Opts.Values<string>().ToArray());
        }

        private static MultiplaEscolhaGatilhoMetaData MontarMetaMultiEscolha(JToken JEtapa, string Tipo, string EtapaID)
        {
            var Opts = JEtapa["opcoes"] ?? JEtapa["Opcoes"];
            return new MultiplaEscolhaGatilhoMetaData(Tipo, EtapaID, Opts.Values<string>().ToArray());
        }

        private static PontuacaoGatilhoMetaData MontarMetaPontuacao(JToken JEtapa, string Tipo, string EtapaID)
        {
            var JLimites = JEtapa["limites"] ?? JEtapa["Limites"];
            var JDe = JLimites["de"] ?? JLimites["De"];
            var JAte = JLimites["ate"] ?? JLimites["Ate"];

            return new PontuacaoGatilhoMetaData(Tipo, EtapaID, JDe.Value<byte>(), JAte.Value<byte>());

        }

        private static ClassificacaoGatilhoMetaData MontarMetaClassificacao(JToken JEtapa, string Tipo, string EtapaID)
        {
            var Estrelas = JEtapa["estrelas"] ?? JEtapa["Estrelas"];
            return new ClassificacaoGatilhoMetaData(Tipo, EtapaID, Estrelas.Value<byte>());
        }


    }
}
