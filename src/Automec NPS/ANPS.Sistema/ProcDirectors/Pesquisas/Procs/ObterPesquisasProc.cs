using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Pesquisas;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Pesquisas
{
    internal class ObterPesquisasProc : DirectorProcessadorBase<ObterPesquisasProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;
        private readonly bool _IncluirArquivadas;

        internal class SkeletonObj : SkeletonBase
        {
            public PesquisaReg[] PesquisasReg { get; set; }
            public bool RetornarVazio { get; set; }
        }

        public ObterPesquisasProc(Sistema Sistema, int ClienteID, bool IncluirArquivadas) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _IncluirArquivadas = IncluirArquivadas;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            var Ret = new ResultSet();
            Ret.Adicionar("Pesquisas", Skeleton.PesquisasReg.Select(MontarPesquisa).ToArray());

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        private object MontarPesquisa(PesquisaReg Pesquisa)
        {
            return new
            {
                Pesquisa.RegistroID,
                Pesquisa.Nome,
                Pesquisa.Descricao,
                Pesquisa.Criacao,
                Revisao = Pesquisa.UltimaRevisao,
                Ativa = !Pesquisa.Arquivada
            };
        }

        #endregion

        public async Task ObterPesquisas()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterPesquisas));

            Skeleton.PesquisasReg = await DServices.Pesquisas.ObterPesquisas(_ClienteID, _IncluirArquivadas).IgnoreCtx();
            if (!Skeleton.PesquisasReg.Any()) Skeleton.RetornarVazio = true;

        }
    }
}
