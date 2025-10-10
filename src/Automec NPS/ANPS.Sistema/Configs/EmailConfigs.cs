using ANPS.Lib.Bases;
using ANPS.Lib.SvcsDedicados;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class EmailConfigs : ConfigsBase, IEmailSenderConfigs
{
    public EmailConfigs(IConfiguration Configurations) : base(Configurations, "Email")
    {
        NomeOrigem = Configurations.GetValue<string>("AppNome");
    }

    #region Implementation of IEmailSenderConfigs

    public string MailServer { get; private set; }
    public int Porta { get; private set; }
    public string Senha { get; private set; }
    public string Username { get; private set; }
    public bool UsaSSL { get; private set; }
    public string EmailOrigem { get; private set; }
    public string NomeOrigem { get; }
    public int Timeout { get; private set; }

    #endregion
}