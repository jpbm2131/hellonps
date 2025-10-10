using ANPS.Data;
using ANPS.UIBuilder;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Sistema.Bridges
{
    public class UINPSStorer : INPSUIStore
    {
        private readonly Sistema _Sistema;
        private readonly DataServices _DServices;

        public UINPSStorer(Sistema Sistema, DataServices DServices)
        {
            _Sistema = Sistema;
            _DServices = DServices;

        }

        #region Implementation of INPSUIStore

        public Task<RetOk> SalvarPreview(string PreviewID, string PreviewHtml)
        {
            try
            {
                var Caminho = Path.Combine(_Sistema.Configs.Pesquisas.PathPreview, $"{PreviewID}.json");
                Arquivos.GarantirDiretorio(_Sistema.Configs.Pesquisas.PathPreview);
                File.WriteAllText(Caminho, PreviewHtml);
                return Task.FromResult(new RetOk());
            } catch (Exception Ex)
            {
                return Task.FromResult(new RetOk(Ex));
            }

        }

        public RetornoDeOperacao<string> ObterPreviewData(string PreviewID)
        {
            var Caminho = Path.Combine(_Sistema.Configs.Pesquisas.PathPreview, $"{PreviewID}.json");
            return new RetornoDeOperacao<string>(File.ReadAllText(Caminho));
        }

        #endregion
    }
}
