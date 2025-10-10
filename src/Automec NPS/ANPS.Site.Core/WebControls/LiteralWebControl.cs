namespace ANPS.Site.Core.WebControls
{
    public class LiteralWebControl : WebControl
    {
        public LiteralWebControl(string Texto) : base("texto")
        {
            this.Texto = Texto ?? throw new ArgumentNullException(nameof(Texto), "O valor do parâmetro não pode ser nulo.");
        }

        public string Texto { get; }

        protected override void ContruirComponente()
        {
        }

        public override string Render()
        {
            return this.Texto;
        }
    }
}
