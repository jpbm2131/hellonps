using ANPS.API.Code.Params.NPS;
using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using ANPS.Shared.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/nps")]
    [ApiController]
    [Authorize]
    public class NPSController : Code.Controllers.AuthController
    {
        public NPSController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        [HttpGet]
        [SwaggerOperation(Tags = ["NPS"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        [Route("{PesquisaCode}")]
        [AllowAnonymous]
        public async Task<IProtocolo<IObjetoDinamico>> ObterDadosNPS([FromRoute] string PesquisaCode)
        {

            try
            {
                if (!PesquisaCodeHelper.ValidarCodigoDePesquisa(PesquisaCode)) return await ResponseErro<IObjetoDinamico>(new InvalidOperationException("Código de pesquisa inválido"), 100, 400);
                var PesquisaID = PesquisaCodeHelper.ObterPesquisaID(PesquisaCode);

                var Ret = await Sistema.Services.NPS.ObterNPSInfo(PesquisaID);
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


        [HttpPost]
        [SwaggerOperation(Tags = ["NPS"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        [Route("{PesquisaCode}/resposta")]
        [AllowAnonymous]
        public async Task<IProtocolo<Done>> SalvarRespostaNPS([FromRoute] string PesquisaCode, RespostaParams Params)
        {

            try
            {
                if (!PesquisaCodeHelper.ValidarCodigoDePesquisa(PesquisaCode)) return await ResponseErro<Done>(new InvalidOperationException("Código de pesquisa inválido"), 100, 400);
                var PesquisaID = PesquisaCodeHelper.ObterPesquisaID(PesquisaCode);

                var Ret = await Sistema.Services.NPS.SalvarRespostaNPS(Params.ToDTO(PesquisaID));
                if (!Ret) return await ResponseErro<Done>(Ret.Exception);

                return await ResponseOk(new Done());

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [SwaggerOperation(Tags = ["NPS"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        [Route("{NPSID:int}/visualizar")]
        public async Task<IProtocolo<IObjetoDinamico>> VisualizarNPS([FromRoute] int NPSID)
        {

            try
            {
                var Ret = await Sistema.Services.NPS.ObterNPSView(NPSID, ClienteID, this.Sessao.UsuarioID);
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
