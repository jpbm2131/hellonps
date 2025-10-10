using System.Net.Mail;

namespace ANPS.Lib.SvcsDedicados
{
    public class EMail
    {
        public required MailEnvelope Envelope { get; init; }
        public required MailConteudo Conteudo { get; init; }
        public List<Attachment> Anexos => [];

    }

    public class MailConteudo
    {
        public bool EhTextoPuro { get; set; }
        public string Body { get; set; }
    }

    public class MailEnvelope
    {
        public required string Assunto { get; set; }
        public required MailAddress Destino { get; set; }

        public MailAddressCollection CC = new();

        public MailAddressCollection BCC = new();

    }
}
