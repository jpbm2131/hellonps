using ANPS.Site.Core.Models.Campanha;

namespace ANPS.Site.Core.WebControls
{
    public class CardsCampanhasWebControl : WebControl
    {
        private readonly CampanhaViewModel[] _CampanhaItens;

        public CardsCampanhasWebControl(CampanhaViewModel[] CampanhaItens)
        {
            _CampanhaItens = CampanhaItens;
        }
        protected override void ContruirComponente()
        {
            this.AddClass("cards-wrapper");

            foreach (var Campanha in _CampanhaItens)
            {
                this.Controls.Add(new CardCampanhaWebControl(Campanha));
            }
        }
    }
}
