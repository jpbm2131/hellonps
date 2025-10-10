namespace ANPS.Site.Core.Pages
{
    public class PageTitle : Attribute
    {
        public PageTitle(string Titulo)
        {
            this.Titulo = Titulo;
        }

        public string Titulo { get; set; }
    }
}
