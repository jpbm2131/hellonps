using ANPS.Lib.Attributes;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Auth.Permissoes;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/sistema")]
    [ApiController]
    [Authorize]
    public class SistemaController : Code.Controllers.AuthController
    {
        public SistemaController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        [HttpGet]
        [Route("permissoes")]
        [SwaggerOperation(Tags = ["Sistema"])]
        [ResponseCodes<IProtocolo<IPermissao[]>>(200, 400, 401)]
        [AllowAnonymous]
        [TecView]
        public async Task<IProtocolo<IPermissao[]>> ObterTodasAsPermissoes([FromHeader, Requerido] string Authorization)
        {
            if (!base.CheckTechView(Authorization)) return await RequerAcessoTech<IPermissao[]>();

            try
            {
                var Cache = PermissoesCache.ObterOuInstanciar(Sistema.Services.Auth.ObterPermissoesDoSistema);
                return await ResponseOk(Cache.ObterTodasAsPermissoes());
            } catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }



    }
}
