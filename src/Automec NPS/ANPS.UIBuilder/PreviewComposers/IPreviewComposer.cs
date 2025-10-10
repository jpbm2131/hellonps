using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    internal interface IPreviewComposer
    {
        bool CanParse(JToken J);
        Task<RetornoDeOperacao<string>> ComporPreview(JToken JDados);
    }
}
