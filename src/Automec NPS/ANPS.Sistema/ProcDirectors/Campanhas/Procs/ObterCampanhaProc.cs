using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Estrutural;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.DTOs.Pesquisas;
using ANPS.Shared.Factoryes;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterCampanhaProc : DirectorProcessadorBase<ObterCampanhaProc.SkeletonObj, ResultSet>
    {
        private readonly int _CampanhaID;
        private readonly int _ClienteID;

        internal class SkeletonObj : SkeletonBase
        {
            public int? NPSCalc;

            public CampanhaReg Campanha { get; set; }
            public DepartamentoReg Departamento { get; set; }
            public EstabelecimentoReg Estabelecimento { get; set; }
            public PesquisaReg Pesquisa { get; set; }
            public DisparoReg[] Disparos { get; set; }
            public EtapaDeGatilho[] EtapasDeGatilho { get; set; }
            public JArray JEtapas { get; set; }
            public JToken[] JEtapasDeGatilho { get; set; }
            public Gatilho[] Gatilhos { get; set; }
            public object OperadoresDeGatilho { get; set; }
        }

        public ObterCampanhaProc(Sistema Sistema, int CampanhaID, int ClienteID) : base(Sistema, new SkeletonObj())
        {
            _CampanhaID = CampanhaID;
            _ClienteID = ClienteID;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            return Task.Run(ObterResultadoAsync).GetAwaiter().GetResult();
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> ObterResultadoInternoAsync()
        {
            var Operadores = await DServices.Identidades.ObterTodosOsOperadores(_ClienteID);

            var Ret = new ResultSet();

            Ret.Adicionar("Campanha", CriarRetCampanha(Skeleton.Campanha, Operadores));
            Ret.Adicionar("Setorizacao", CriarEstabelecimento());
            Ret.Adicionar("Pesquisa", CriarRetPesquisa(Skeleton.Pesquisa));
            Ret.Adicionar("Disparos", CriarRetDisparos(Skeleton.Disparos, Operadores));
            Ret.Adicionar("EtapasDeGatilho", Skeleton.EtapasDeGatilho);
            Ret.Adicionar("Gatilhos", Skeleton.Gatilhos);
            Ret.Adicionar("OperadoreDeGatilho", Skeleton.OperadoresDeGatilho);
            Ret.Adicionar("GraphData", MontarDadosDosGraficos());

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        private object MontarDadosDosGraficos()
        {

            return new
            {
                Dados = new
                {
                    Completas = Skeleton.Disparos.Sum(X => X.QuantCompletadas),
                    Parciais = Skeleton.Disparos.Sum(X => X.QuantParciais),
                    Enviados = Skeleton.Disparos.Sum(X => X.QuantDisparos)
                },
                NPS = Skeleton.NPSCalc
            };

        }

        private object CriarEstabelecimento()
        {
            return new
            {
                Estabelecimento = new ObjetoNomeIndex(Skeleton.Estabelecimento.RegistroID, Skeleton.Estabelecimento.Nome),
                Departamento = new ObjetoNomeIndex(Skeleton.Departamento.RegistroID, Skeleton.Departamento.Nome)
            };

        }

        private static object CriarRetDisparos(DisparoReg[] Disparos, OperadorReg[] Operadores)
        {
            return new
            {

                Disparos = Disparos.Select(X => new
                {
                    X.RegistroID,
                    X.Canal,
                    TotalEnvios = X.QuantDisparos,
                    TotalParciais = X.QuantParciais,
                    TotalCompletadas = X.QuantCompletadas,
                    X.Criacao,
                    X.Agendamento,
                    X.Status,
                    Criador = Operadores.Cast<IReadOnlyObjetoNomeIndex>().FirstOr(Y => Y.RegistroID.Equals(X.OperadorID), new ObjetoNomeIndex(0, "N/D")),
                }),

                TotalEnvios = Disparos.Sum(X => X.QuantDisparos),
                TotalParciais = Disparos.Sum(X => X.QuantParciais),
                TotalCompletadas = Disparos.Sum(X => X.QuantCompletadas)
            };

        }

        private static object CriarRetPesquisa(PesquisaReg Pesquisa)
        {
            return new
            {
                Pesquisa.RegistroID,
                Pesquisa.Nome,
                Pesquisa.Descricao
            };

        }

        private static object CriarRetCampanha(CampanhaReg Campanha, OperadorReg[] Operadores)
        {

            return new
            {
                Campanha.RegistroID,
                Campanha.Nome,
                Campanha.Descricao,
                Campanha.Criacao,
                Campanha.Validade,
                Operador = Operadores.Cast<IReadOnlyObjetoNomeIndex>().FirstOr(Y => Y.RegistroID.Equals(Campanha.CriadorID), new ObjetoNomeIndex(0, "N/D")),
            };

        }

        #endregion

        public async Task ObterCampanha()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterCampanha));

            Skeleton.Campanha = await DServices.Campanhas.ObterCampanha(_CampanhaID).IgnoreCtx();
            if (Skeleton.Campanha is null) SetErro(new NotFoundException("Campanha não encontrada"));

        }
        public async Task ObterDepartamento()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterCampanha));
            SetExec(nameof(ObterDepartamento));

            Skeleton.Departamento = await DServices.Estrutural.ObterDepartamento(Skeleton.Campanha.DepartamentoID).IgnoreCtx();
            Skeleton.Estabelecimento = await DServices.Estrutural.ObterEstabelecimento(Skeleton.Departamento.EstabelecimentoID).IgnoreCtx();

        }

        public void ValidarCampanha()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterDepartamento));
            SetExec(nameof(ValidarCampanha));

            if (Skeleton.Estabelecimento.ClienteID != _ClienteID) SetErro(new NotFoundException("Campanha não encontrada"), "A campanha não pertence ao cliente de sessão");

        }

        public async Task ObterPesquisa()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ValidarCampanha));
            SetExec(nameof(ObterPesquisa));

            Skeleton.Pesquisa = await DServices.Pesquisas.ObterPesquisa(Skeleton.Campanha.PesquisaID).IgnoreCtx();
            Skeleton.JEtapas = JArray.Parse(Skeleton.Pesquisa.JsonEtapas);
        }

        public async Task ObterDisparos()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ValidarCampanha));
            SetExec(nameof(ObterDisparos));

            Skeleton.Disparos = await DServices.Campanhas.ObterDisparos(Skeleton.Campanha.RegistroID).IgnoreCtx();

        }


        public void CarregarEtapasParaGatilhos()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterPesquisa));
            SetExec(nameof(CarregarEtapasParaGatilhos));

            string[] TiposGatilhados = ["resposta longa", "escolha unica", "multipla escolha", "pontuacao", "classificacao"];

            Skeleton.JEtapasDeGatilho = Skeleton.JEtapas.Where(X =>
            {
                var TipoStr = (X["tipo"] ?? X["Tipo"]).Value<string>().ToLowerInvariant().RemoverAcentos();
                return TiposGatilhados.Any(Y => Y.Equals(TipoStr));

            }).ToArray();


            Skeleton.EtapasDeGatilho = Skeleton.JEtapasDeGatilho.Select(X => ConstruirEtapaDeGatilho(X, Skeleton.JEtapas))
            .ToArray();

        }

        private static EtapaDeGatilho ConstruirEtapaDeGatilho(JToken J, JArray JEtapas)
        {

            var Titulo = (J["titulo"] ?? J["Titulo"]).Value<string>();
            var ID = (J["id"] ?? J["ID"]).Value<string>();
            var Tipo = (J["tipo"] ?? J["Tipo"]).Value<string>();

            var EtapasIDs = JEtapas.Select(X => (X["id"] ?? X["ID"]).Value<string>()).ToArray();
            var EtapaNum = Array.IndexOf(EtapasIDs, ID) + 1;

            return new EtapaDeGatilho()
            {
                Titulo = Titulo,
                ID = ID,
                TipoString = Tipo,
                EtapaNumero = EtapaNum
            };
        }

        public async Task MontarGatilhos()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(MontarGatilhos));
            CheckExec(nameof(CarregarEtapasParaGatilhos));
            CheckExec(nameof(ObterPesquisa));

            var GatilhosSetups = await DServices.Campanhas.ObterGatilhosDaCampanha(_CampanhaID).IgnoreCtx();
            Skeleton.Gatilhos = Skeleton.JEtapasDeGatilho.Select(X => CriarGatilho(X, GatilhosSetups)).ToArray();


        }

        private static Gatilho CriarGatilho(JToken JEtapa, GatilhoSetupReg[] GatilhosSetups)
        {

            var Meta = GatilhosMetaDataFactory.ConstruirMetaDataDaEtapa(JEtapa);
            var Setups = GatilhosSetups.Where(X => X.EtapaID.Equals((JEtapa["id"] ?? JEtapa["Id"])!.Value<string>())).ToArray();

            return new Gatilho()
            {
                MetaData = Meta,
                Setups = Setups ?? []
            };

        }

        public async Task CarregarUsuariosParaGatilhos()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarUsuariosParaGatilhos));

            var Opers = await DServices.Identidades.ObterTodosOsOperadores(_ClienteID).IgnoreCtx();
            var Associacoes = await DServices.Identidades.ObterTodasAssociacoesDoCliente(_ClienteID).IgnoreCtx();
            var Contas = await DServices.Auth.ObterContasDosOperadores(Opers.Select(X => X.RegistroID).ToArray());

            Skeleton.OperadoresDeGatilho = Opers.Where(X =>
            {
                return Associacoes.FirstOrDefault(Y => Y.OperadorID.Equals(X.RegistroID)).ClassesDeAcesso < Shared.Sessao.ClassesDeAcesso.SU_OPERADOR;
            }).Select(X =>
            {
                return new
                {
                    X.RegistroID,
                    X.Nome,
                    Email = Contas.FirstOrDefault(Z => Z.RegistroID.Equals(X.RegistroID)).Username
                };

            }).ToArray();



        }

        public async Task ObterGraphData()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterGraphData));
            SetExec(nameof(ObterDisparos));

            Skeleton.NPSCalc = await DServices.Campanhas.ObterNPSDaCampanha(_CampanhaID).IgnoreCtx();

            //Os dados de gráficos de barras serão montados no Result do processador.
        }
    }


}
