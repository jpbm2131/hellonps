using ANPS.API.Code.Params.Pesquisas;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using ANPS.UIBuilder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/pesquisas")]
    [ApiController]
    [Authorize]
    public class PesquisasController : Code.Controllers.AuthController
    {

        public PesquisasController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        [HttpGet]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> ObterPesquisas([FromQuery] bool IncluirArquivadas = false)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Pesquisas.ObterPesquisas(this.ClienteID, IncluirArquivadas);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Retorno.Obter<object[]>("Pesquisas"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpPost]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [Route("etapas/criarpreview")]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> CriarPreviewEtapa()
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                using var Reader = new StreamReader(Request.Body);
                var Body = await Reader.ReadToEndAsync();

                var Ret = await PreviewComposer.CriarPreview(Body, Sistema.NPSStorer).IgnoreCtx();
                if (!Ret)
                {
                    Log.Error(Ret.Exception, "Ocorreu um erro gerando a prévia");
                    return await ResponseErro<IObjetoDinamico>(Ret.Exception);
                }

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(new
                {
                    previewid = Ret.Retorno
                });

                return await ResponseOk(ModelFact.ObterModelMap(true));

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }
        [HttpGet]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [Route("etapas/preview/{PreviewID}")]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        public IActionResult ObterPreviewEtapa([FromRoute] string PreviewID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet))
            {
                throw new InvalidOperationException("Não autorizado");
            }


            try
            {

                var Ret = Sistema.Services.Pesquisas.ObterPreviewData(PreviewID);
                return Content(Ret.Retorno);

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpPost]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [Route("pesquisa")]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> CriarPesquisa([FromRoute] int PesquisaID, NovaPesquisaParams Params)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Pesquisas.CriarPesquisa(Params.ToDTO(Sessao.ClienteID), Sessao.Operador.RegistroID);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Dados"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpPut]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [Route("pesquisa/{PesquisaID:int}")]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> AlterarPesquisa([FromRoute] int PesquisaID, PesquisaParams Params)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Pesquisas.AlterarPesquisa(Params.ToDTO(PesquisaID, Sessao.ClienteID), Sessao.Operador.RegistroID);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Dados"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [Route("pesquisa/{PesquisaID:int}")]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> ObterPesquisa([FromRoute] int PesquisaID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Pesquisas.ObterPesquisa(PesquisaID, Sessao.ClienteID);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new PesquisaModelDirector());
                ModelFact.SetRoot(Ret.Retorno);

                return await ResponseOk(ModelFact.ObterModelMap(true));

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [SwaggerOperation(Tags = ["Pesquisas"])]
        [Route("simulacao/{PesquisaID:int}")]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> ObterSimulacao([FromRoute] int PesquisaID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Pesquisas.ObterSimulacao(PesquisaID, Sessao.ClienteID);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Retorno);

                return await ResponseOk(ModelFact.ObterModelMap(true));

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }
    }
}
