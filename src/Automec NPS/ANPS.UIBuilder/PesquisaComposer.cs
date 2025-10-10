using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    public static class PesquisaComposer
    {
        public static RetornoDeOperacao<string> Criar(JArray JEtapas)
        {
            //Pelo princípio DRY usa o mesmo método de SimulacaoComposer;
            //Neste caso só delega, se for necessário uma implementação específica;
            //Basta aplica-la a este método;
            return SimulacaoComposer.CriarSimulacao(JEtapas);

        }

    }
}
