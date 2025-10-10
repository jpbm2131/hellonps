using System.Net;
using System.Net.Mail;
using Pnukee.Framework.Net;

namespace ANPS.Lib.SvcsDedicados
{
    public class EmailSender
    {
        private readonly IEmailSenderConfigs _Configs;

        public EmailSender(IEmailSenderConfigs Configs)
        {
            _Configs = Configs;
        }

        public async Task<RetOk> EnviarEmail(EMail Email)
        {
            var Origem = new MailAddress(_Configs.EmailOrigem, _Configs.NomeOrigem);

            var Mail = new MailMessage(Origem, Email.Envelope.Destino)
            {
                Body = Email.Conteudo.Body,
                Subject = Email.Envelope.Assunto,
                IsBodyHtml = !Email.Conteudo.EhTextoPuro,
            };

            if (Email.Envelope.BCC.Any()) foreach (MailAddress Endereco in Email.Envelope.BCC) Mail.Bcc.Add(Endereco);
            if (Email.Envelope.CC.Any()) foreach (MailAddress Endereco in Email.Envelope.BCC) Mail.CC.Add(Endereco);

            try
            {

                using var Cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(_Configs.Timeout));

                using var SmtpClient = new SmtpClient(_Configs.MailServer, _Configs.Porta);
                SmtpClient.EnableSsl = _Configs.UsaSSL;
                SmtpClient.Timeout = _Configs.Timeout;
                SmtpClient.Credentials = new NetworkCredential(_Configs.Username, _Configs.Senha);

                var TaskEnvio = SmtpClient.SendMailAsync(Mail, Cts.Token);

                // cancela de fora se estourar o tempo  
                var Completed = await Task.WhenAny(TaskEnvio, Task.Delay(Timeout.InfiniteTimeSpan, Cts.Token));
                if (Completed != TaskEnvio)
                {
                    SmtpClient.SendAsyncCancel();               // tenta abortar
                    throw new TimeoutException("SMTP não respondeu dentro do prazo.");
                }

                await TaskEnvio; // propaga erro se houver
                return new RetOk();

            } catch (Exception Ex)
            {
                return new RetOk(Ex);
            }

        }

    }

    public interface IEmailSenderConfigs
    {
        public string MailServer { get; }
        public int Porta { get; }

        public string Senha { get; }
        public string Username { get; }
        public bool UsaSSL { get; }
        public string EmailOrigem { get; }
        public string NomeOrigem { get; }
        public int Timeout { get; }
    }

}
