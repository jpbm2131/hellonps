using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/clientes")]
    [ApiController]
    [Authorize]
    public class ClientesController : Code.Controllers.AuthController
    {
        public ClientesController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        [HttpGet]
        [Route("dashboard/home")]
        [SwaggerOperation(Tags = ["Clientes"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<IObjetoDinamico>> ObterHomeDashBoard()
        {
            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Clientes.ObterHomeDashBoard(this.ClienteID);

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
        [Route("cliente")]
        [SwaggerOperation(Tags = ["Clientes"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        [SwaggerIgnore()]
        public Task<IProtocolo<IObjetoDinamico>> AdicionarCliente()
        {
            throw new NotImplementedException();

        }

        [HttpGet]
        [Route("clientes")]
        [SwaggerOperation(Tags = ["Clientes"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        [SwaggerIgnore()]
        public Task<IProtocolo<IObjetoDinamico>> ObterCliente()
        {
            throw new NotImplementedException();

        }

        [HttpPut]
        [Route("cliente/{clienteid:int}")]
        [SwaggerOperation(Tags = ["Clientes"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        [SwaggerIgnore()]
        public Task<IProtocolo<IObjetoDinamico>> AlterarCliente()
        {
            throw new NotImplementedException();

        }


    }
}
