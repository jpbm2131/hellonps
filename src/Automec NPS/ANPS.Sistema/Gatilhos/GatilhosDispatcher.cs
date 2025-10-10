using System.Net.Mail;
using System.Text;
using ANPS.Data;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Lib.SvcsDedicados;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.NPS;
using ANPS.Shared.DTOs.Pesquisas;
using ANPS.Sistema.Gatilhos;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using Pnukee.TemplateParser;
using Serilog;

namespace ANPS.Sistema
{
    internal class GatilhosDispatcher
    {
        private readonly DataServices _DServices;
        private readonly Sistema _Sistema;
        private readonly SessaoNPSReg _SessaoNPS;
        private readonly Pesquisa _Pesquisa;
        private readonly GatilhoSetupReg[] _Gatilhos;

        private readonly Dictionary<string, GatilhoEmail> _DicEnvios = [];
        private readonly string _NomeCampanha;

        public GatilhosDispatcher(Sistema Sistema, SessaoNPSReg SessaoNPS, Pesquisa Pesquisa, GatilhoSetupReg[] Gatilhos, string NomeCampanha)
        {
            _DServices = Sistema.DataServices;
            _Sistema = Sistema;
            _SessaoNPS = SessaoNPS;
            _Pesquisa = Pesquisa;
            _Gatilhos = Gatilhos;
            _NomeCampanha = NomeCampanha;
            this.Log = Sistema.Logger.CriarContexto("GatilhosDispatcher");
        }

        private ILogger Log { get; }

        public async Task ProcessarGatilhos()
        {
            if (!_Gatilhos.SafeAny())
            {
                Log.Information("Não há gatilhos para processar");
                return;
            }

            var JEtapas = _Pesquisa.JsonEtapas;
            var Respostas = JArray.Parse(_SessaoNPS.JsonRespostas);

            var JEtapasFiltradas = new List<JToken>();
            var JRespostasFiltradas = new List<JToken>();

            var EtapasIDs = _Gatilhos.Select(X => X.EtapaID).Distinct().ToArray();

            foreach (var EtapaID in EtapasIDs)
            {
                foreach (var JEtapa in JEtapas) if (EtapasIDs.Any(X => X.Equals(JEtapa.Value<string>("id")))) JEtapasFiltradas.Add(JEtapa);
                JRespostasFiltradas.AddRange(
                    Respostas.Where(
                        Resposta => Resposta.Value<string>("EtapaID").Equals(EtapaID)
                    )
                );
            }


            var Agrupamentos = AgruparRespostas(JRespostasFiltradas.ToArray(), JEtapasFiltradas.ToArray());
            if (!Agrupamentos.Any())
            {
                Log.Debug("Nenhum gatilho a ser aplicado.");
                return;
            }


            var Gatilhos = this.ClassificarGatilhos(Agrupamentos);
            var GatilhosValidos = this.FiltrarGatilhos(Gatilhos, Respostas);

            await EnviarEmails(GatilhosValidos, Respostas).IgnoreCtx();

        }

        private async Task EnviarEmails(GatilhoSetup[] GatilhosValidos, JArray Respostas)
        {
            if (!GatilhosValidos.Any()) return;

            var Emails = GatilhosValidos.SelectMany(X => X.Emails).Distinct().ToArray();

            var Dados = new ParserData(new
            {
                Campanha = _NomeCampanha,
                Data = DateTime.Now.ToString("g"),
                _Sistema.Configs.AppNome,
                _Sistema.Configs.Gerais.AppUrl,
                QA = ExtrairQAs(Respostas)
            });


            var Template = Pnukee.TemplateParser.TemplateParser.Parse(
                Encoding.UTF8.GetString(Properties.Resources.email_gatilho_template),
                Dados);

            foreach (var Email in Emails)
            {
                var EmailObj = new EMail
                {
                    Envelope = new MailEnvelope()
                    {
                        Assunto = "Pesquisa NPS realizada - Notificação de Gatilho",
                        Destino = new MailAddress(Email),
                    },
                    Conteudo = new MailConteudo()
                    {
                        Body = Template,
                    }
                };

                await _Sistema.EnviarEmail(EmailObj).IgnoreCtx();
            }

        }

        private QA[] ExtrairQAs(JArray Respostas)
        {


            return Respostas.Select(X => new QA()
            {
                Pergunta = X.Value<string>("Texto"),
                Resposta = X.Value<string>("StrResposta") ?? ExtrairTipo(X)
            }).ToArray();
        }

        private string ExtrairTipo(JToken JToken)
        {
            var Tipo = JToken.Value<int>("Tipo");
            if (Tipo == 8) return "[Imagem Exibida]";
            if (Tipo == 10) return "[Texto Exibido]"; //Texto

            return "N/D";

        }

        private GatilhoSetup[] FiltrarGatilhos(GatilhoSetup[] Gatilhos, JArray Respostas)
        {

            foreach (var Setup in Gatilhos)
            {
                Setup.Validar(Respostas.FirstOrDefault(X => X.Value<string>("EtapaID").Equals(Setup.EtapaID)));
            }

            return Gatilhos.Where(X => X.Aplicavel).ToArray();

        }

        private GatilhoSetup[] ClassificarGatilhos((GatilhoSetupReg[] Gatilhos, JToken JResposta)[] Instrucoes)
        {
            var MetaDatas = new List<GatilhoSetup>();

            foreach ((GatilhoSetupReg[] Gatilhos, JToken JResposta) Instrucao in Instrucoes)
            {
                foreach (var Gatilho in Instrucao.Gatilhos)
                {
                    var JSetups = JArray.Parse(Gatilho.JSetup);

                    foreach (var JSetup in JSetups)
                    {
                        MetaDatas.Add(GatilhoSetup.Parse((JObject)JSetup, Instrucao.JResposta.Value<string>("TipoStr"), Gatilho.EtapaID));
                    }

                }

            }

            return MetaDatas.ToArray();

        }

        private (GatilhoSetupReg[] Gatilhos, JToken JResposta)[] AgruparRespostas(JToken[] JRespostasFiltradas, JToken[] JEtapasFiltradas)
        {

            var Ret = new List<(
                GatilhoSetupReg[] Gatilhos,
                JToken JRespostasFiltradas)>();

            foreach (JObject JResposta in JRespostasFiltradas)
            {
                var Gatilhos = _Gatilhos.Where(X => X.EtapaID.Equals(JResposta.Value<string>("EtapaID"))).ToArray();
                if (!Gatilhos.Any()) continue;

                var EtapaDaResposta = JEtapasFiltradas.FirstOrDefault(X => X.Value<string>("id").Equals(JResposta.Value<string>("EtapaID")));
                JResposta.Add("TipoStr", EtapaDaResposta["tipo"]);
                Ret.Add((Gatilhos, JResposta));
            }

            return Ret.ToArray();

        }
    }

    internal class QA
    {
        public string Pergunta { get; set; }
        public string Resposta { get; set; }
    }

    internal class GatilhoEmail
    {
    }
}
