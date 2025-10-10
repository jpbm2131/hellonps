using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Shared.DTOs.NPS;
using ANPS.Shared.DTOs.Pesquisas;
using ANPS.Sistema.Gerais;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Sistema.ProcDirectors.NPS;

internal class SalvarRespostaNPSProc : DirectorProcessadorBase<SalvarRespostaNPSProc.SkeletonObj, bool>
{
    private readonly Resposta _Resposta;

    internal class SkeletonObj : SkeletonBase
    {

        public SessaoNPSReg SessaoNPS { get; set; }
        public Pesquisa Pesquisa { get; set; }
        public bool EhNovaSessao { get; set; }
        public bool EhFinal { get; set; }
        public bool FinalizandoNPS { get; set; }
    }

    public SalvarRespostaNPSProc(Sistema Sistema, Resposta Resposta) : base(Sistema, new SkeletonObj())
    {
        _Resposta = Resposta ?? throw new ArgumentNullException(nameof(Resposta));
    }

    #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

    protected override RetornoDeOperacao<bool> ObterResultadoInterno()
    {
        //Retornar o objeto solicitado
        return new RetornoDeOperacao<bool>(true);
    }

    #endregion

    public async Task ObterSessaoNPS()
    {

        if (!Skeleton.EhValido) return;
        SetExec(nameof(ObterSessaoNPS));

        Skeleton.SessaoNPS = await DServices.NPS.ObterSessaoNPS(_Resposta.NPSID, true).IgnoreCtx();
        if (Skeleton.SessaoNPS is null) SetErro(new NotFoundException("NPS não encontrado"));

    }

    public async Task CarregarPesquisa()
    {
        if (!Skeleton.EhValido) return;
        SetExec(nameof(CarregarPesquisa));
        CheckExec(nameof(ObterSessaoNPS));

        Skeleton.Pesquisa = (await DServices.Pesquisas.ObterPesquisa(Skeleton.SessaoNPS.PesquisaID).IgnoreCtx()).ToDTO();
        Skeleton.EhFinal = (_Resposta.EtapaNum == Skeleton.Pesquisa.JsonEtapas.Count());
        Skeleton.FinalizandoNPS = Skeleton.EhFinal && !Skeleton.SessaoNPS.Finalizada;
    }

    public async Task SalvarResposta()
    {
        if (!Skeleton.EhValido) return;
        SetExec(nameof(SalvarResposta));
        CheckExec(nameof(CarregarPesquisa));

        var JRespostaRet = RespostaBuilder.CriarJResposta(Skeleton.Pesquisa, _Resposta.EtapaNum, _Resposta.Valor, this.Log);
        if (!JRespostaRet)
        {
            SetErro(new InvalidOperationException("Não foi possível processar a resposta", JRespostaRet.Exception), "Ocorreu um erro parseando a resposta");
            return;
        }

        Skeleton.EhNovaSessao = Skeleton.SessaoNPS.JsonRespostas.IsNullOrEmpty();

        var Respostas = JArray.Parse(Skeleton.SessaoNPS.JsonRespostas.Ou("[]"));
        Skeleton.SessaoNPS.JsonRespostas = RespostaBuilder.InserirRespostaNaSessao(Respostas, JRespostaRet.Retorno).ToString();

        var RetSalva = await DServices.NPS.SalvarSessao(Skeleton.SessaoNPS).IgnoreCtx();
        if (!RetSalva) SetErro(new InvalidOperationException("Ocorreu um erro salvando a resposta", RetSalva.Exception), "Erro salvando resposta da sessão");

    }

    public async Task AtualizarContadoresDisparos()
    {
        if (!Skeleton.EhValido) return;
        SetExec(nameof(AtualizarContadoresDisparos));
        CheckExec(nameof(SalvarResposta));

        //Os registradores já foram atualizados em
        //Outros requests
        if (Skeleton.SessaoNPS.Finalizada) return;

        var Pesquisa = Skeleton.Pesquisa;

        if (Skeleton.FinalizandoNPS)
        {
            var RetCounters = await DServices.Campanhas.AumentarFinalizados(Skeleton.SessaoNPS.DisparoID, Pesquisa.JsonEtapas.Count() > 1).IgnoreCtx();
            if (!RetCounters)
            {
                SetErro(new InvalidOperationException("Ocorreu um erro processando a resposta", RetCounters.Exception), "Não foi possível atualizar os contadores de disparo");
                return;
            }


            var RetSessao = await DServices.NPS.FinalizarSessao(Skeleton.SessaoNPS.RegistroID).IgnoreCtx();
            if (!RetSessao)
            {
                SetErro(new InvalidOperationException("Ocorreu um erro processando a resposta", RetSessao.Exception), "Não foi possível finalizar a sessão nps");
                return;
            }

            return;
        }

        //A parcial será salva somente se for a primeira resposta
        //da sessão de NPS, caso contrário, o contador de parcial
        //já foi incrementado em requests anteriores.
        if (!Skeleton.EhNovaSessao) return;

        var RetParcial = await DServices.Campanhas.AumentarParciais(Skeleton.SessaoNPS.DisparoID).IgnoreCtx();
        if (!RetParcial) SetErro(new InvalidOperationException("Ocorreu um erro processando a resposta", RetParcial.Exception), "Não foi possível atualizar os contadores de disparo");

    }

    public async Task AtualizarEnvio()
    {

        if (!Skeleton.EhValido) return;
        SetExec(nameof(AtualizarEnvio));
        CheckExec(nameof(SalvarResposta));

        var EhFinal = Skeleton.EhFinal;

        var Reg = await DServices.NPS.ObterEnvioDeConvite(Skeleton.SessaoNPS.EnvioID).IgnoreCtx();

        if (Skeleton.FinalizandoNPS)
        {
            Reg.Status = Shared.DTOs.Campanhas.StatusDeEnvio.TOTALMENTE_RESPONDIDO;
            Reg.ConcluidoEm = DateTime.Now;
        } else
        {
            Reg.Status = Shared.DTOs.Campanhas.StatusDeEnvio.PARCIALMENTE_RESPONDIDO;
        }

        var Ret = await DServices.Campanhas.SalvarEnvio(Reg).IgnoreCtx();
        if (!Ret) SetErro(new InvalidOperationException("Ocorreu um erro processando a resposta", Ret.Exception), "Ocorreu um erro atualizando as datas e status do envio");

    }

    public async Task CalcularNPS()
    {
        if (!Skeleton.EhValido) return;
        SetExec(nameof(CalcularNPS));
        CheckExec(nameof(CarregarPesquisa));
        CheckExec(nameof(ObterSessaoNPS));
        CheckExec(nameof(SalvarResposta));

        if (!Skeleton.FinalizandoNPS) return;

        var CalcNPSRet = CalculadorDeMedia.CalcularNPS(JArray.Parse(Skeleton.SessaoNPS.JsonRespostas), Skeleton.Pesquisa);
        if (!CalcNPSRet) return;

        var Ret = await DServices.NPS.SalvarNPSDaSessao(Skeleton.SessaoNPS.RegistroID, CalcNPSRet.Retorno).IgnoreCtx();
        if (!Ret) SetErro(new InvalidOperationException("Não foi possível salvar valor do NPS"));

    }

    public async Task ProcessarGatilhos()
    {
        if (!Skeleton.EhValido) return;
        SetExec(nameof(ProcessarGatilhos));
        CheckExec(nameof(CarregarPesquisa));
        CheckExec(nameof(ObterSessaoNPS));
        CheckExec(nameof(SalvarResposta));

        if (!Skeleton.FinalizandoNPS) return;

        var Gatilhos = await DServices.Campanhas.ObterGatilhosDaCampanha(Skeleton.SessaoNPS.CampanhaID).IgnoreCtx();
        if (!Gatilhos.Any()) return;

        var Dispatcher = new GatilhosDispatcher(Sistema, Skeleton.SessaoNPS, Skeleton.Pesquisa, Gatilhos, (await DServices.Campanhas.ObterCampanha(Skeleton.SessaoNPS.CampanhaID).IgnoreCtx()).Nome);
        await Dispatcher.ProcessarGatilhos();
    }
}

file static class RespostaBuilder
{
    public static JArray InserirRespostaNaSessao(JArray JEtapas, JObject JEtapaResposta)
    {

        var EtapaNumeroNova = JEtapaResposta.Value<int>("EtapaNumero");

        if (!JEtapas.Any())
        {
            // Regra 1: JArray vazio, adiciona o novo elemento
            JEtapas.Add(JEtapaResposta);
            return JEtapas;
        }

        // Verifica se já existe algum elemento com a mesma EtapaNumero
        var Existente = JEtapas
            .Children<JObject>()
            .FirstOrDefault(X => X.Value<int>("EtapaNumero") == EtapaNumeroNova);

        if (Existente != null)
        {
            // Regra 2: Substitui o elemento existente
            int Index = JEtapas.IndexOf(Existente);
            JEtapas[Index] = JEtapaResposta;

            return JEtapas;
        }

        // Regra 3: Inserir mantendo a ordenação por EtapaNumero
        JEtapas.Add(JEtapaResposta); // adiciona temporariamente

        // Reordena por EtapaNumero (se necessário)
        var Ordenado = new JArray(JEtapas
            .Children<JObject>()
            .OrderBy(X => X.Value<int>("EtapaNumero")));

        JEtapas.Clear();

        foreach (var Etapa in Ordenado)
        {
            JEtapas.Add(Etapa);
        }

        return JEtapas;

    }
    public static RetornoDeOperacao<JObject> CriarJResposta(Pesquisa Pesquisa, int EtapaNumero, string Resposta, ILogger Logger)
    {
        try
        {
            var Log = Logger.CriarContexto("RespostaBuilder");

            if (EtapaNumero < 1 || Pesquisa.JsonEtapas.Count() < EtapaNumero) return new RetornoDeOperacao<JObject>(new InvalidOperationException("Numero de etapa inválido"));

            var JEtapa = Pesquisa.JsonEtapas[EtapaNumero - 1];
            var Tipo = ObterTipoDaEtapa(JEtapa);

            if (Tipo == TiposDeEtapas.INDEFINIDO) return new RetornoDeOperacao<JObject>(Log.ToErrorException(new InvalidOperationException("Erro processando a resposta"), "A classe não oferece suporte para o tipo contido no json da etapa"));
            if (!ValidarRequerido(Resposta, JEtapa)) return new RetornoDeOperacao<JObject>(new InvalidOperationException("A resposta é requerida para esta etapa"));
            if (!ValidarTipoDeResposta(Resposta, JEtapa, Tipo, Log)) return new RetornoDeOperacao<JObject>(new InvalidOperationException("A resposta é incompatível com a etapa"));

            return CriarJResposta(JEtapa, EtapaNumero, Resposta, Tipo);

        } catch (Exception Ex)
        {
            return new RetornoDeOperacao<JObject>(Ex);
        }


    }
    private static RetornoDeOperacao<JObject> CriarJResposta(JToken JEtapa, int EtapaNumero, string Resposta, TiposDeEtapas Tipo)
    {
        return new RetornoDeOperacao<JObject>(JObject.FromObject(new
        {
            EtapaNumero,
            Tipo = (int)Tipo,
            Nome = (JEtapa["titulo"] ?? JEtapa["Titulo"]).Value<string>(),
            Texto = ObterDescritivoDaResposta(JEtapa, Tipo),
            Resposta = ObterRespostaTipada(Resposta, Tipo),
            StrResposta = ObterStringResposta(Resposta, Tipo),
            EtapaID = JEtapa.Value<string>("id")
        }));

    }

    private static string ObterDescritivoDaResposta(JToken JEtapa, TiposDeEtapas Tipo)
    {
        switch (Tipo)
        {
            case TiposDeEtapas.RESPOSTA_CURTA:
            case TiposDeEtapas.RESPOTA_LONGA:
            case TiposDeEtapas.CLASSIFICACAO:
            case TiposDeEtapas.DATA:
            case TiposDeEtapas.ESCOLHA_MULTIPLA:
            case TiposDeEtapas.ESCOLHA_UNICA:
            case TiposDeEtapas.HORA:
            case TiposDeEtapas.IMAGEM:
            case TiposDeEtapas.PONTUACAO:
                var Descricao = (JEtapa["descricao"] ?? JEtapa["descricao"]).Value<string>();
                return ExtrairTextoDoHtml(Descricao).Ou("[Sem descrição");
            case TiposDeEtapas.TEXTO:
                var Texto = (JEtapa["descricao"] ?? JEtapa["descricao"]).Value<string>();
                return ExtrairTextoDoHtml(Texto).Ou("[Sem descrição");
            default:
                return "[Não Suportado]";
        }
    }

    private static string ExtrairTextoDoHtml(string HtmlDescricao)
    {

        if (HtmlDescricao.IsNullOrEmpty()) return null;

        var Doc = new HtmlDocument();
        Doc.LoadHtml(HtmlDescricao);

        // Remove scripts e estilos (opcional, mas recomendado)
        Doc.DocumentNode.Descendants()
            .Where(N => N.Name is "script" or "style")
            .ToList()
            .ForEach(N => N.Remove());

        // Extrai texto puro
        var TextoPuro = Doc.DocumentNode.InnerText;

        // Opcional: limpar quebras de linha e espaços excessivos
        TextoPuro = System.Net.WebUtility.HtmlDecode(TextoPuro); // decodifica entidades HTML
        TextoPuro = string.Join(" ", TextoPuro.Split(new[] { '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Trim();

        return TextoPuro;

    }

    private static string ObterStringResposta(string Resposta, TiposDeEtapas Tipo)
    {
        switch (Tipo)
        {
            case TiposDeEtapas.RESPOSTA_CURTA:
            case TiposDeEtapas.RESPOTA_LONGA:
                return Resposta.IsNullOrEmpty() ? "[Sem Resposta]" : Resposta;
            case TiposDeEtapas.ESCOLHA_MULTIPLA:
            case TiposDeEtapas.ESCOLHA_UNICA:
                return Resposta.Replace(",", ", ").Trim();
            case TiposDeEtapas.CLASSIFICACAO:
                return Resposta.IsNullOrEmpty() ? "[Sem Resposta]" : $"{Resposta} estrelas";
            case TiposDeEtapas.DATA:
                return Resposta.IsNullOrEmpty() ? "[Sem Resposta]" : DateTime.Parse(Resposta).ToString("d");
            case TiposDeEtapas.HORA:
                return Resposta.IsNullOrEmpty() ? "[Sem Resposta]" : $"{Resposta} horas";
            case TiposDeEtapas.PONTUACAO:
                return Resposta.IsNullOrEmpty() ? "[Sem Resposta]" : $"Nota {Resposta}";
            case TiposDeEtapas.IMAGEM:
                return "[Imagem exibida]";
            case TiposDeEtapas.TEXTO:
                return "[Texto apresentado]";
            default:
                return "[Não Suportado]";
        }
    }

    private static object ObterRespostaTipada(string Resposta, TiposDeEtapas Tipo)
    {
        if (Resposta.IsNullOrEmpty()) return null;

        switch (Tipo)
        {
            case TiposDeEtapas.RESPOSTA_CURTA:
            case TiposDeEtapas.RESPOTA_LONGA:
            case TiposDeEtapas.ESCOLHA_MULTIPLA:
            case TiposDeEtapas.ESCOLHA_UNICA:
                return Resposta;
            case TiposDeEtapas.PONTUACAO:
            case TiposDeEtapas.CLASSIFICACAO:
                return Convert.ToInt32(Resposta);
            case TiposDeEtapas.DATA:
                return DateTime.Parse(Resposta);
            case TiposDeEtapas.HORA:
                return TimeOnly.Parse(Resposta);
            case TiposDeEtapas.IMAGEM:
            case TiposDeEtapas.TEXTO:
                return null;
            default:
                return null;
        }
    }


    private static bool ValidarRequerido(string Resposta, JToken JEtapa)
    {
        var Requerida = (JEtapa["requerida"] ?? JEtapa["Requerida"]).Value<bool>();
        if (!Requerida) return true;

        return Resposta.Trim().Length > 0;
    }

    private static TiposDeEtapas ObterTipoDaEtapa(JToken JEtapa)
    {
        var Tipo = (JEtapa["tipo"] ?? JEtapa["Tipo"]).Value<string>().ToLowerInvariant().RemoverAcentos();

        return Tipo switch
        {
            "pontuacao" => TiposDeEtapas.PONTUACAO,
            "data" => TiposDeEtapas.DATA,
            "hora" => TiposDeEtapas.HORA,
            "resposta longa" => TiposDeEtapas.RESPOTA_LONGA,
            "resposta curta" => TiposDeEtapas.RESPOSTA_CURTA,
            "imagem" => TiposDeEtapas.IMAGEM,
            "classificacao" => TiposDeEtapas.CLASSIFICACAO,
            "multipla escolha" => TiposDeEtapas.ESCOLHA_MULTIPLA,
            "escolha unica" => TiposDeEtapas.ESCOLHA_UNICA,
            "texto" => TiposDeEtapas.TEXTO,
            _ => TiposDeEtapas.INDEFINIDO
        };
    }

    private static bool ValidarTipoDeResposta(string Resposta, JToken JEtapa, TiposDeEtapas TipoResposta, ILogger Log)
    {

        //A validação de requerido é feito em outro método.
        //Se chegar aqui, isso ja precisa ter sido validado antes.
        if (Resposta.IsNullOrEmpty()) return true;

        switch (TipoResposta)
        {
            case TiposDeEtapas.ESCOLHA_MULTIPLA:
            case TiposDeEtapas.ESCOLHA_UNICA:
                return ValidarOpcoes(Resposta, JEtapa, TipoResposta, Log);
            case TiposDeEtapas.PONTUACAO:
            case TiposDeEtapas.CLASSIFICACAO:
                if (!Resposta.IsNumeric()) return false;
                return ValidarLimitesDaResposta(Convert.ToInt32(Resposta), JEtapa, TipoResposta, Log);
            case TiposDeEtapas.HORA:
            case TiposDeEtapas.DATA:
                return ValidarDateTime(Resposta, TipoResposta);
            default:
                return true;
        }

    }

    private static bool ValidarOpcoes(string Resposta, JToken JEtapa, TiposDeEtapas TipoResposta, ILogger Log)
    {
        var Opcoes = (JEtapa["Opcoes"] ?? JEtapa["opcoes"]).Select(X => X.Value<string>().ToLowerInvariant()).ToArray();

        switch (TipoResposta)
        {
            case TiposDeEtapas.ESCOLHA_UNICA:
                return Opcoes.Any(X => X.Equals(Resposta, StringComparison.InvariantCultureIgnoreCase));
            case TiposDeEtapas.ESCOLHA_MULTIPLA:
                var Respostas = Resposta.Split(',').Select(X => X.Trim());
                var Valido = Respostas.All(X => Opcoes.Contains(X, StringComparer.OrdinalIgnoreCase));
                if (!Valido) Log.Error("Existem opções que não estão contidas na pesquisa");
                return Valido;
            default:
                throw Log.ToFatalException(new ArgumentOutOfRangeException(nameof(TipoResposta), TipoResposta, null), "O método não consege processar este tipo de etapa");
        }

    }

    private static bool ValidarDateTime(string Resposta, TiposDeEtapas TipoResposta)
    {
        if (TipoResposta == TiposDeEtapas.HORA) return TimeOnly.TryParse(Resposta, out var _);
        return DateTime.TryParse(Resposta, out var _);
    }

    private static bool ValidarLimitesDaResposta(int Resposta, JToken JEtapa, TiposDeEtapas TipoResposta, ILogger Log)
    {
        var Max = 0;
        var Min = 0;

        switch (TipoResposta)
        {
            case TiposDeEtapas.CLASSIFICACAO:
                Max = (JEtapa["estrelas"] ?? JEtapa["Estrelas"]).Value<int>();
                break;
            case TiposDeEtapas.PONTUACAO:
                var JLimites = (JEtapa["limites"] ?? JEtapa["Limites"]);
                Min = (JLimites["de"] ?? JLimites["De"]).Value<int>();
                Max = (JLimites["ate"] ?? JLimites["Ate"]).Value<int>();
                break;
        }

        if (Resposta < Min || Resposta > Max)
        {
            Log.Error("O valor da resposta está fora da escala ({Escala}).", $"{Min}-{Max}");
            return false;
        }

        return true;

    }
}