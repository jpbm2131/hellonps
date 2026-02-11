using ANPS.Data.Campanhas.Filtros;
using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.Helpers;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class ObterEnviosProc : DirectorProcessadorBase<ObterEnviosProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;
        private readonly FiltrosDeDisparos _Filtros;
        private readonly int _Pagina;
        private readonly int _QuantPorPagina;

        internal class SkeletonObj : SkeletonBase
        {
            public EnvioReg[] Envios { get; set; }
            public int TotalPaginas { get; set; }
        }

        public ObterEnviosProc(Sistema Sistema, int ClienteID, FiltrosDeDisparos Filtros, int Pagina, int QuantPorPagina = 30) : base(Sistema, new SkeletonObj())
        {
            if (Filtros == null) throw new ArgumentNullException(nameof(Filtros));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ClienteID);

            _ClienteID = ClienteID;
            _Filtros = Filtros;
            _Pagina = Pagina;
            _QuantPorPagina = QuantPorPagina;
        }



        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            //Retornar o objeto solicitado

            var Ret = new ResultSet();

            Ret.Adicionar("Paginacao", new
            {
                Paginas = Skeleton.TotalPaginas,
                Paginado = _Pagina > 0,
                Pagina = _Pagina > 0 ? _Pagina : 1,
                QuantPorPagina = _Pagina > 0 ? _QuantPorPagina : int.MaxValue
            });

            Ret.Adicionar("Envios", Skeleton.Envios.Select(PrepararEnvio).ToArray());

            return new RetornoDeOperacao<ResultSet>(Ret);

        }

        private object PrepararEnvio(EnvioReg Envio)
        {
            return new
            {
                Envio.RegistroID,
                Envio.Destino,
                Envio.DisparadoEm,
                Envio.UltimaAbertura,
                Envio.Status,
                Envio.ConcluidoEm,
                ShareLink = Sistema.Configs.Gerais.NPSLinkPrefixo.CombineEndPoints(PesquisaCodeHelper.GerarCodigo(Envio.RegistroID))
            };

        }

        #endregion

        public async Task ObterRegistros()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterRegistros));

            Skeleton.Envios = await DServices.Campanhas.ObterEnvios(_Filtros, _Pagina, _QuantPorPagina).IgnoreCtx();

        }

        public void GerarLinks()
        {
            //Será construído no build final;
        }

        public async Task ValidarCliente()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarCliente));
            //CheckExec(nameof());

            if (_Filtros.CampanhaID > 0)
            {
                var RetC = await DServices.Campanhas.ObterClienteIDDaCampanha(_Filtros.CampanhaID).IgnoreCtx();
                if (RetC == 0 || RetC != _ClienteID) SetErro(new NotFoundException("Campanha não encontrada"));
            }

            var RetD = await DServices.Campanhas.ObterClienteIDDoDisparo(_Filtros.DisparoID).IgnoreCtx();
            if (RetD == 0 || RetD != _ClienteID) SetErro(new NotFoundException("Campanha não encontrada"));


        }

        public async Task ObterTotalDePaginas()
        {
            if (!Skeleton.EhValido) return;
            if (!Skeleton.Envios.Any()) return;

            Skeleton.TotalPaginas = await DServices.Campanhas.CalcularTotalDePaginas(_Filtros, _QuantPorPagina).IgnoreCtx();
        }
    }

}

