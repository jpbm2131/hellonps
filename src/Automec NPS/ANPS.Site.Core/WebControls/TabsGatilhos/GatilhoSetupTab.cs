using ANPS.Site.Core.Models.Campanha;

namespace ANPS.Site.Core.WebControls;

internal abstract class GatilhoSetupTab : WebControl
{
    protected Gatilho Gatilho { get; }

    protected GatilhoSetupTab(Gatilho Gatilho)
    {
        this.Gatilho = Gatilho;
    }
    protected void CriarActionEmail()
    {
        this.Append("div", "instrucao").InserirTexto("Enviar o resultado da pesquisa para:");
        this.Append("input", "form-control js-tagify tagify--custom-dropdown", [
            new TagAttribute("placeholder", "Informe o usuário ou e-mail"),
            new TagAttribute("value", ""), // Colocar os valores
        ]);
        this.Append("div", "tagify-feedback js-tagify-feedback d-none");

    }
}