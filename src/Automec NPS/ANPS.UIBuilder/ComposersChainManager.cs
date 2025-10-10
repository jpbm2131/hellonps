using System.Collections.Immutable;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal static class ComposersChainManager
    {
        private static readonly Lazy<ImmutableArray<IPreviewComposer>> _PreviewComposers = new(InitPreviewChain, LazyThreadSafetyMode.ExecutionAndPublication);
        private static readonly Lazy<ImmutableArray<IEtapaUIComposer>> _FlowComposers = new(InitFlowChain, LazyThreadSafetyMode.ExecutionAndPublication);


        private static INPSUIStore _Storer;

        private static ImmutableArray<IPreviewComposer> InitPreviewChain()
        {
            return [
                ..Assembly.GetExecutingAssembly()
                    .GetTypes()
                    .Where(X => X.IsAssignableTo(typeof(IPreviewComposer)) &&
                                X is { IsInterface: false, IsAbstract: false } &&
                                !X.IsAssignableTo(typeof(IEtapaUIComposer)))
                    .Select(X => (IPreviewComposer)Activator.CreateInstance(X, _Storer))
            ];

        }
        private static ImmutableArray<IEtapaUIComposer> InitFlowChain()
        {
            return [
                ..Assembly.GetExecutingAssembly()
                    .GetTypes()
                    .Where(X => X.IsAssignableTo(typeof(IEtapaUIComposer)) && X is { IsInterface: false, IsAbstract: false })
                    .Select(X => (IEtapaUIComposer)Activator.CreateInstance(X))
            ];

        }
        public static RetornoDeOperacao<IPreviewComposer> ObterPreviewComposer(JToken JsonDados, INPSUIStore Storer)
        {
            _Storer = Storer;

            var Composers = _PreviewComposers.Value; // inicializa se necessário
            var Composer = Composers.FirstOrDefault(X => X.CanParse(JsonDados));

            if (Composer is null) return new RetornoDeOperacao<IPreviewComposer>(new InvalidOperationException("O Composer para o set de dados não foi encontrado"));

            return new RetornoDeOperacao<IPreviewComposer>(Composer);
        }

        public static RetornoDeOperacao<IEtapaUIComposer> ObterFlowComposer(JToken JsonDados)
        {
            var Composers = _FlowComposers.Value; // inicializa se necessário
            var Composer = Composers.FirstOrDefault(X => X.CanParse(JsonDados));

            if (Composer is null) return new RetornoDeOperacao<IEtapaUIComposer>(new InvalidOperationException("O Composer para o set de dados não foi encontrado"));

            return new RetornoDeOperacao<IEtapaUIComposer>(Composer);
        }
    }
}
