using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder;

internal interface IEtapaUIComposer
{
    bool CanParse(JToken J);
    string CriarHtmlDaEtapa(int EtapaIndex, JObject JDados);
}