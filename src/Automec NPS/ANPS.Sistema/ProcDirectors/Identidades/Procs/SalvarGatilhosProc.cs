using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Pesquisas;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Sistema.ProcDirectors.Identidades.Procs
{
    internal class SalvarGatilhosProc : DirectorProcessadorBase<SalvarGatilhosProc.SkeletonObj, bool>
    {
        private readonly int _CampanhaID;
        private readonly int _ClienteID;
        private readonly JToken _JsonGatilhos;

        internal class SkeletonObj : SkeletonBase
        {
            public string[] IDsEtapasValidas;
            public GatilhoSetupReg[] GatilhosReg { get; set; }
            public PesquisaReg PesquisaReg { get; set; }
            public JArray JEtapas { get; set; }
            public JToken[] GatilhosValidos { get; set; }
        }

        public SalvarGatilhosProc(Sistema Sistema, int CampanhaID, int ClienteID, JToken JsonGatilhos) : base(Sistema, new SkeletonObj())
        {
            _CampanhaID = CampanhaID;
            _ClienteID = ClienteID;
            _JsonGatilhos = JsonGatilhos;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

        protected override RetornoDeOperacao<bool> ObterResultadoInterno()
        {
            //Retornar o objeto solicitado
            return new RetornoDeOperacao<bool>(true);
        }

        #endregion

        public async Task ValidarCliente()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarCliente));
            //CheckExec(nameof());

            var DonoID = await DServices.Campanhas.ObterClienteIDDaCampanha(_CampanhaID).IgnoreCtx();
            if (!DonoID.Equals(_ClienteID)) SetErro(new NotFoundException("Campanha não encontrada"), "O cliente da campanha não é o mesmo da sessão logada");

        }

        public async Task CarregarGatilhos()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarGatilhos));
            //CheckExec(nameof());

            Skeleton.GatilhosReg = await DServices.Campanhas.ObterGatilhosDaCampanha(_CampanhaID).IgnoreCtx();
            if (!Skeleton.GatilhosReg.SafeAny()) Skeleton.GatilhosReg = [];

        }

        public async Task SalvarGatilhos()
        {

            var GatilhosValidos = _JsonGatilhos.Where(X => Skeleton.IDsEtapasValidas.Any(Y => Y.Equals(X.Value<string>("GatilhoEtapaID")))).ToArray();
            Skeleton.GatilhosValidos = GatilhosValidos;


            // Saídas
            var IDsParaExcluir = new List<int>();

            // Índices por EtapaID preservando ordem de entrada
            var RegistrosSalvos = Skeleton.GatilhosReg
                .GroupBy(Tk => Tk.EtapaID)
                .ToDictionary(X => X.Key, X => X.Select(Kv => Kv.RegistroID).ToList());

            var NovosSetups = GatilhosValidos
                .Where(X => X["Setups"].Any())
                .Select(X => new GatilhoSetupReg()
                {
                    CampanhaID = _CampanhaID,
                    EtapaID = X.Value<string>("GatilhoEtapaID"),
                    JSetup = X["Setups"].ToString()
                }).GroupBy(X => X.EtapaID)
                .ToDictionary(X => X.Key, X => X.ToList());

            // União de chaves para tratar todas as Etapas presentes em A ou B
            var TodosIDsSalvos = new HashSet<string>(RegistrosSalvos.Keys);
            TodosIDsSalvos.UnionWith(NovosSetups.Keys);

            foreach (var Etapa in TodosIDsSalvos)
            {
                var StpsAntigos = RegistrosSalvos.TryGetValue(Etapa, out var Reg) ? Reg : [];
                var NovosStps = NovosSetups.TryGetValue(Etapa, out var LNovos) ? LNovos : [];

                int M = Math.Min(NovosStps.Count(), StpsAntigos.Count());

                // Copia pareado por índice
                for (int I = 0; I < M; I++) NovosStps[I].RegistroID = StpsAntigos[I];

                // Sobra em A => marcar para exclusão no banco
                if (StpsAntigos.Count > NovosStps.Count)
                    IDsParaExcluir.AddRange(StpsAntigos.Skip(NovosStps.Count()));

                // Sobra em B => permanece com RegistroID zerado (não tocar)
            }

            //Exclui os IDs sobressalentes
            var RemocaoOk = await DServices.Campanhas.RemoverGatilhos(IDsParaExcluir.ToArray()).IgnoreCtx();
            if (!RemocaoOk)
            {
                SetErro("Não foi possível remover gatilhos sobresalentes");
                return;
            }

            var Regs = NovosSetups.Select(X => X.Value).SelectMany(X => X).ToArray();
            var RetSalva = await DServices.Campanhas.SalvarGatilhos(Regs).IgnoreCtx();
            if (!RetSalva) SetErro("Ocorreu um erro salvando os itens", RetSalva.Exception);


        }

        public async Task CarregarPesquisa()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarPesquisa));

            Skeleton.PesquisaReg = await DServices.Pesquisas.ObterPesquisaDaCampanha(_CampanhaID);
            Skeleton.JEtapas = JArray.Parse(Skeleton.PesquisaReg.JsonEtapas);
        }

        public async Task LimparGatilhosOrfaos()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarPesquisa));

            CarregarEtapasParaGatilhos();

            var RemocaoOk = await DServices.Campanhas.RemoverGatilhosOrfaos(_CampanhaID, Skeleton.IDsEtapasValidas).IgnoreCtx();
            if (!RemocaoOk) SetErro("Ocorreu um erro removendo os gatilhos orfãos");


        }

        private void CarregarEtapasParaGatilhos()
        {

            string[] TiposGatilhados = ["resposta longa", "escolha unica", "multipla escolha", "pontuacao", "classificacao"];

            Skeleton.IDsEtapasValidas = Skeleton.JEtapas.Where(X =>
            {
                var TipoStr = (X["tipo"] ?? X["Tipo"]).Value<string>().ToLowerInvariant().RemoverAcentos();
                return TiposGatilhados.Any(Y => Y.Equals(TipoStr));

            }).Select(X => (X["id"] ?? X["id"]).Value<string>()).ToArray();




        }

    }

}
