using ANPS.Shared.DTOs.Pesquisas;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Sistema.Gerais
{
    internal static class CalculadorDeMedia
    {
        /// <summary>
        /// Calcula o NPS das pontuações das respostas válidas de uma pesquisa.
        /// </summary>
        /// <remarks>
        /// Este método processa respostas JSON de uma pesquisa, valida sua consistência com a estrutura da pesquisa
        /// e calcula a média das pontuações das respostas consideradas válidas.
        /// </remarks>
        /// <param name="JRespostas">Array JSON contendo as respostas da pesquisa.</param>
        /// <param name="Pesquisa">Objeto Pesquisa contendo a estrutura e etapas da pesquisa.</param>
        /// <returns>Resultado da operação contendo a média calculada ou informações de erro.</returns>
        public static RetornoDeOperacao<double> CalcularNPS(JArray JRespostas, Pesquisa Pesquisa)
        {
            // Verifica se há respostas disponíveis para cálculo
            if (JRespostas is null || !JRespostas.SafeAny()) return new RetornoDeOperacao<double>(new MediaCalcException("Não há respostas para calcular"));

            // Filtra apenas respostas que podem ser pontuadas
            var RespostasValidas = JRespostas.Where(ChecarEhPontuado).ToArray();
            if (!RespostasValidas.Any()) return new RetornoDeOperacao<double>(new MediaCalcException("Não há respostas métricas na pesquisa"));

            // Extrai números das etapas das respostas válidas
            var EtapasNum = RespostasValidas.Select(Y => Y.Value<int>("EtapaNumero")).ToArray();
            var ColEtapas = new List<JObject>();

            // Valida consistência entre respostas e estrutura da pesquisa
            foreach (var EtapaNum in EtapasNum)
            {
                if ((EtapaNum - 1) > Pesquisa.JsonEtapas.Count()) return new RetornoDeOperacao<double>(new MediaCalcException("A pesquisa fornecida é incongruente com as respostas"));
                var JEtapa = (JObject)Pesquisa.JsonEtapas[EtapaNum - 1];
                if (!ValidarEtapaDeTipoNPS(JEtapa)) return new RetornoDeOperacao<double>(new MediaCalcException("A pesquisa fornecida é incongruente com as respostas"));
                ColEtapas.Add(JEtapa);
            }

            // Extrai limites das etapas para cálculo
            var Limites = ExtrairLimites(ColEtapas.ToArray());

            var NotasNPS = ObterMatrizDeNotasNPS(RespostasValidas.Select(X => X.Value<int>("Resposta")).ToArray(), Limites);


            return new RetornoDeOperacao<double>(CalcularNPS(NotasNPS));

        }

        /// <summary>
        /// Calcula o Net Promoter Score (NPS) com base nas notas normalizadas fornecidas.
        /// </summary>
        /// <remarks>
        /// O NPS é uma métrica de satisfação do cliente que classifica os respondentes em três categorias:
        /// Promotores (notas ≥ 9), Detratores (notas ≤ 6) e Neutros (notas entre 7 e 8).
        /// A fórmula do NPS é: (Promotores - Detratores) / Total de respondentes × 100.
        /// </remarks>
        /// <param name="NotasNormalizadas">Coleção de notas normalizadas dos clientes (escala de 0 a 10).</param>
        /// <returns>O valor do NPS calculado como porcentagem, ou 0 se não houver notas.</returns>
        public static double CalcularNPS(IEnumerable<double> NotasNormalizadas)
        {
            var Total = 0;
            var Promotores = 0;
            var Detratores = 0;

            // Contabiliza promotores, detratores e total de respondentes
            foreach (var Score in NotasNormalizadas)
            {
                Total++;

                switch (Score)
                {
                    case >= 9.0:
                        Promotores++;
                        break;
                    case <= 6.0:
                        Detratores++;
                        break;
                }
                // neutros não contam
            }

            // Retorna 0 se não houver notas para evitar divisão por zero
            if (Total == 0) return 0;

            // Calcula o NPS conforme fórmula padrão
            return ((double)(Promotores - Detratores) / Total) * 100.0;
        }

        private static double[] ObterMatrizDeNotasNPS(int[] Notas, IReadOnlyList<EtapaLimites> Limites)
        {
            return Notas.Select(
                (Nota, I) => ConverterEscalaDe10(Nota, Limites[I].Minimo, Limites[I].Maximo))
                .ToArray();

        }

        /// <summary>
        /// Extrai os limites de pontuação para cada etapa a partir de objetos JSON.
        /// </summary>
        /// <remarks>
        /// Processa etapas de classificação e pontuação, convertendo os limites definidos em JSON
        /// para objetos EtapaLimites. As etapas devem vir previamente filtradas antes da chamada deste método.
        /// </remarks>
        /// <param name="JEtapas">Array de objetos JSON representando as etapas do processo.</param>
        /// <returns>Array de limites de pontuação para cada etapa processada.</returns>
        private static EtapaLimites[] ExtrairLimites(JObject[] JEtapas)
        {
            //ALERTA: As etapas ja devem vir filtradas neste método!

            var Limites = new List<EtapaLimites>();

            foreach (JObject J in JEtapas)
            {
                var Tipo = (J["tipo"] ?? J["Tipo"]).Value<string>().ToLowerInvariant().RemoverAcentos();
                if (Tipo == "classificacao")
                {
                    Limites.Add(new EtapaLimites()
                    {
                        Minimo = 0,
                        Maximo = (J["estrelas"] ?? J["Estrelas"]).Value<int>()
                    });

                    continue;
                }

                if (Tipo == "pontuacao")
                {
                    var JLimite = J["limites"] ?? J["Limites"];
                    Limites.Add(new EtapaLimites()
                    {
                        Minimo = (JLimite["de"] ?? JLimite["De"]).Value<int>(),
                        Maximo = (JLimite["ate"] ?? JLimite["Ate"]).Value<int>()
                    });

                    continue;
                }

            }

            return Limites.ToArray();

        }

        /// <summary>
        /// Valida se a etapa é do tipo NPS com base no tipo especificado.
        /// </summary>
        /// <remarks>
        /// Verifica se o tipo da etapa corresponde a "classificacao" ou "pontuacao",
        /// considerando variações de acentuação e case sensitivity.
        /// </remarks>
        /// <param name="JEtapa">Objeto JSON contendo as propriedades da etapa.</param>
        /// <returns>True se a etapa for do tipo NPS válido, caso contrário False.</returns>
        private static bool ValidarEtapaDeTipoNPS(JObject JEtapa)
        {
            var Tipo = (JEtapa["tipo"] ?? JEtapa["Tipo"]).Value<string>().RemoverAcentos().ToLowerInvariant();
            return (Tipo.Equals("classificacao") || Tipo.Equals("pontuacao"));
        }


        /// <summary>
        /// Converte um valor de uma escala personalizada para uma escala de 0 a 10.
        /// </summary>
        /// <remarks>
        /// Realiza uma conversão linear proporcional baseada nos valores mínimo e máximo da escala original.
        /// </remarks>
        /// <param name="Valor">Valor a ser convertido na escala original.</param>
        /// <param name="Min">Valor mínimo da escala original.</param>
        /// <param name="Max">Valor máximo da escala original.</param>
        /// <returns>Valor convertido para a escala de 0 a 10.</returns>
        /// <exception cref="ArgumentException">Lançada quando o valor máximo não é maior que o mínimo.</exception>
        private static double ConverterEscalaDe10(double Valor, double Min, double Max)
        {
            if (Max <= Min) throw new ArgumentException("O valor máximo deve ser maior que o mínimo.");
            return ((Valor - Min) / (Max - Min)) * 10.0;
        }

        /// <summary>
        /// Verifica se uma etapa é pontuada com base no seu tipo.
        /// </summary>
        /// <param name="JResposta">Token JSON contendo informações da etapa.</param>
        /// <returns>True se a etapa for de pontuação ou classificação, caso contrário False.</returns>
        private static bool ChecarEhPontuado(JToken JResposta)
        {
            var Tipo = (TiposDeEtapas)JResposta.Value<int>("Tipo");

            switch (Tipo)
            {
                case TiposDeEtapas.PONTUACAO: return true;
                case TiposDeEtapas.CLASSIFICACAO: return true;
                default: return false;
            }

        }
    }

    internal struct EtapaLimites
    {
        public int Minimo { get; init; }
        public required int Maximo { get; init; }
    }

    internal class MediaCalcException : Exception
    {
        public MediaCalcException(string Mensagem) : base(Mensagem)
        {
        }
    }
}
