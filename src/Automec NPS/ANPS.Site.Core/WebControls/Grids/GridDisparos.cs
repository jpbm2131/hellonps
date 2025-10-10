using ANPS.Shared.DTOs.Campanhas;
using ANPS.Site.Core.Models.Campanha;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls.Grids
{
    public class GridDisparos : GridWebControlBase<DisparoDataViewModel>
    {
        public GridDisparos(IEnumerable<DisparoDataViewModel> Dados) : base(Dados)
        {
        }

        #region Overrides of GridWebControlBase<DisparoDataViewModel>

        protected override GridRow ObterHeaderRow(IEnumerable<DisparoDataViewModel> Dados)
        {
            return new GridRow("Tipo,Data,Status,Envios,Parciais,Completadas,Usuário");
        }

        protected override GridRow ObterDataRow(DisparoDataViewModel DataItem)
        {
            var Ret = new GridRow([
                ObterLogoCel(DataItem),
                DataItem.Criacao.ToString("g"),
                ObterStatus(DataItem),
                DataItem.TotalEnvios.ToString(),
                DataItem.TotalParciais.ToString(),
                DataItem.TotalCompletadas.ToString(),
                DataItem.Criador.Nome
            ]);

            Ret.AddAttribute(new TagAttribute("data-disparo-id", DataItem.RegistroID.ToString()));

            return Ret;
        }

        private GridCel ObterStatus(DisparoDataViewModel DataItem)
        {
            var Span = new WebControl("span", $"badge status-disp-{(int)DataItem.Status}").InserirTexto(DataItem.Status.ToNome());
            return new GridCel(Span);
        }

        private GridCel ObterLogoCel(DisparoDataViewModel DataItem)
        {
            var IconeCls = DataItem.Canal switch
            {
                CanaisDeDisparo.WHATS_FUSION => "fa-brands fa-whatsapp me-2",
                _ => throw new ArgumentOutOfRangeException()
            };

            var Icone = new WebControl("i", $"{IconeCls} me-2");

            return new GridCel(Icone, Alinhamento.CENTRO);
        }

        #endregion
    }
}
