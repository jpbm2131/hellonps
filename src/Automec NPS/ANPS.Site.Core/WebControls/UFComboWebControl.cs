using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace ANPS.Site.Core.WebControls
{
    public class UFComboWebControl : WebControl
    {
        public UFComboWebControl() : base("select")
        {

        }

        public UFModos ModoExibicao { get; set; }
        public UFModos ModoValor { get; set; }
        public string CorClass { get; set; }
        public ControlSizes Tamanho { get; set; }
        public bool Disabled { get; set; }
        public bool ReadOnly { get; set; }
        public bool Oculto { get; set; }
        public bool Requerido { get; set; }

        protected override void ContruirComponente()
        {

            var UFItens = UFs.ObterUFs();

            foreach (UF UF in UFItens)
            {
                var Opt = this.Append("option").InserirTexto((ModoExibicao == UFModos.SIGLA) ? UF.Sigla : UF.Nome);
                Opt.AddAttribute("value", (ModoValor == UFModos.SIGLA) ? UF.Sigla : UF.Nome);
            }


            var CustomClasses = this.CssClass.Ou(string.Empty);
            var DisabledClass = string.Empty;
            var OcultoClass = string.Empty;

            if (this.Disabled)
            {
                DisabledClass = "disabled";
                this.AddAttribute(new TagAttribute("disabled"));

            }
            if (this.Oculto) OcultoClass = "d-none";
            if (this.ReadOnly) this.AddAttribute(new TagAttribute("readonly"));
            if (this.Requerido) this.AddAttribute(new TagAttribute("required"));

            var Cls = $"form-select {this.Tamanho.ObterBootstrapSz("form-select-")} {OcultoClass} {DisabledClass} {CustomClasses}";
            this.AddClass(Cls.SuperTrim());

        }
    }

    public enum UFModos
    {
        SIGLA,
        NOME

    }
}
