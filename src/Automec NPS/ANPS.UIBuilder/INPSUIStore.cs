using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    public interface INPSUIStore
    {
        Task<RetOk> SalvarPreview(string PreviewID, string Dados);
        RetornoDeOperacao<string> ObterPreviewData(string PreviewID);
    }
}
