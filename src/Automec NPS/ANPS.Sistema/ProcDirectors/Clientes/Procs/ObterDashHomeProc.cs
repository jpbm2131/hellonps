using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Clientes.Procs
{
    internal class ObterDashHomeProc : DirectorProcessadorBase<ObterDashHomeProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;

        internal class SkeletonObj : SkeletonBase
        {
            public InfoDisparos DadosDisparo { get; set; }
            public int? NPSGlobal { get; set; }
            public HistoricoNPS[] NPSHistorico { get; set; }
            public KeyValuePair<int, int>[] Outliers { get; set; }
        }

        public ObterDashHomeProc(Sistema Sistema, int ClienteID) : base(Sistema, new SkeletonObj())
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ClienteID);
            _ClienteID = ClienteID;
        }


        #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            return ObterResultadoInternoAsync().GetAwaiter().GetResult();
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> ObterResultadoInternoAsync()
        {
            var Ret = new ResultSet();

            Ret.Adicionar("Disparos", Skeleton.DadosDisparo);
            Ret.Adicionar("NPS", Skeleton.NPSGlobal);
            Ret.Adicionar("Historico", MontarHistorico());
            Ret.Adicionar("Outliers", await MontarOutliers().IgnoreCtx());

            return new RetornoDeOperacao<ResultSet>(Ret);

        }

        private object[] MontarHistorico()
        {

            var Agora = DateTime.Now;
            var Ret = new List<HistoricoNPS>();

            for (var I = 5; I >= 0; I--)
            {
                var MesReferencia = new DateTime(Agora.Year, Agora.Month, 1).AddMonths(-I);

                var Existente = Skeleton.NPSHistorico.FirstOrDefault(X => X.DataReferencia.Year == MesReferencia.Year && X.DataReferencia.Month == MesReferencia.Month);

                Ret.Add(Existente ?? new HistoricoNPS
                {
                    DataReferencia = MesReferencia,
                    NPS = 0
                });
            }

            return Ret.ToArray();

        }

        private async Task<object[]> MontarOutliers()
        {

            if (!Skeleton.Outliers.Any()) return [];

            var CampanhaIDs = Skeleton.Outliers.Select(X => X.Key).Distinct().ToArray();
            var Campanhas = await DServices.Campanhas.ObterCampanhasPelosIDs(CampanhaIDs);

            var RetList = new List<object>();

            foreach (var Outlier in Skeleton.Outliers)
            {
                var C = Campanhas.FirstOrDefault(X => X.RegistroID.Equals(Outlier.Key));

                RetList.Add(new
                {
                    Campanha = new ObjetoNomeIndex(C.RegistroID, C.Nome),
                    NPS = Outlier.Value
                });
            }

            return RetList.ToArray();
        }

        #endregion

        public async Task ObterDadosDisparos()
        {
            if (!Skeleton.EhValido) return;

            Skeleton.DadosDisparo = await DServices.Campanhas.ObterDadosDisparosGlobal(_ClienteID).IgnoreCtx();

        }

        public async Task ObterNPSGlobal()
        {
            if (!Skeleton.EhValido) return;

            Skeleton.NPSGlobal = await DServices.Campanhas.ObterNPSGlobal(_ClienteID).IgnoreCtx();
        }

        public async Task ObterLongoDoTempo()
        {
            if (!Skeleton.EhValido) return;

            Skeleton.NPSHistorico = await DServices.Campanhas.ObterLongoDoTempo(_ClienteID).IgnoreCtx();
        }

        public async Task ObterCampanhasOutliers()
        {
            if (!Skeleton.EhValido) return;

            var Ret = await DServices.Campanhas.ObterNPSDasCampanhas(_ClienteID).IgnoreCtx();
            if (!Ret.Any()) Skeleton.Outliers = Ret;

            var Ordenado = Ret.OrderBy(X => X.Value).ToArray();

            var MinLen = Ordenado.Length >= 3 ? 3 : Ordenado.Length;
            var MinData = Ordenado.Take(MinLen).ToArray();

            if (Ordenado.Length < 4)
            {
                Skeleton.Outliers = MinData;
                return;
            }

            var Restantes = Ordenado.Length - MinLen;
            var MaxLen = Restantes >= 3 ? 3 : Restantes;

            var MaxData = Ordenado.TakeLast(MaxLen);

            Skeleton.Outliers = MinData.Concat(MaxData).ToArray();

        }
    }
}
