using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Gatilhos
{
    internal class GatilhoSetupRespostaLonga : GatilhoSetup
    {
        public int TextoMinimo { get; set; }

        protected override void InternalParse(JObject JSetup) => JsonConvert.PopulateObject(JSetup.ToString(), this);
        public override void Validar(JToken JResposta)
        {
            var Valor = base.ObterValor<string>(JResposta);
            this.Aplicavel = (Valor ?? string.Empty).Length > this.TextoMinimo;
        }
    }
    internal class GatilhoSetupMultiplaEscolha : GatilhoSetup
    {
        public string[] Opcoes { get; set; }
        protected override void InternalParse(JObject JSetup) => JsonConvert.PopulateObject(JSetup.ToString(), this);
        public override void Validar(JToken JResposta)
        {
            var Valor = base.ObterValor<string>(JResposta).Split(',');
            this.Aplicavel = this.Opcoes.Intersect(Valor).Any();
        }
    }
    internal class GatilhoSetupEscolhaUnica : GatilhoSetup
    {
        public string[] Opcoes { get; set; }

        protected override void InternalParse(JObject JSetup) => JsonConvert.PopulateObject(JSetup.ToString(), this);
        public override void Validar(JToken JResposta)
        {
            var Valor = base.ObterValor<string>(JResposta).Split(',');
            this.Aplicavel = this.Opcoes.Intersect(Valor).Any();
        }
    }
    internal class GatilhoSetupPontuacao : GatilhoSetup
    {
        public int Nota { get; set; }
        public int Criterio { get; set; }

        protected override void InternalParse(JObject JSetup) => JsonConvert.PopulateObject(JSetup.ToString(), this);
        public override void Validar(JToken JResposta)
        {
            var Valor = base.ObterValor<int>(JResposta);
            this.Aplicavel = Criterio switch
            {
                1 => Valor <= Nota,
                2 => Valor == Nota,
                3 => Valor >= Nota,
                _ => throw new ArgumentOutOfRangeException()
            };

        }
    }
    internal class GatilhoSetupClassificacao : GatilhoSetup
    {
        public int Estrelas { get; set; }
        protected override void InternalParse(JObject JSetup) => JsonConvert.PopulateObject(JSetup.ToString(), this);
        public override void Validar(JToken JResposta)
        {
            this.Aplicavel = ObterValor<int>(JResposta) < this.Estrelas;
        }
    }

    internal abstract class GatilhoSetup
    {

        public string[] Emails { get; set; }
        public string Tipo { get; private set; }
        public string EtapaID { get; private set; }
        protected abstract void InternalParse(JObject JSetup);


        public static GatilhoSetup Parse(JObject JSetup, string Tipo, string EtapaID)
        {

            var TipoNormalizado = Tipo.ToLowerInvariant().RemoverAcentos();

            GatilhoSetup Ret = TipoNormalizado switch
            {
                "classificacao" => new GatilhoSetupClassificacao(),
                "pontuacao" => new GatilhoSetupPontuacao(),
                "multipla escolha" => new GatilhoSetupMultiplaEscolha(),
                "escolha unica" => new GatilhoSetupEscolhaUnica(),
                "resposta longa" => new GatilhoSetupRespostaLonga(),
                _ => throw new NotSupportedException("A factory não suporta esse tipo de etapa para gatilho")
            };

            Ret.InternalParse(JSetup);
            Ret.Tipo = Tipo;
            Ret.EtapaID = EtapaID;

            return Ret;


        }

        public abstract void Validar(JToken JResposta);

        public bool Aplicavel { get; protected set; }
        protected T ObterValor<T>(JToken JResposta) => JResposta.Value<T>("Resposta");

    }
}
