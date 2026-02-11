using ANPS.API.Code.Params.Identidades;
using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using ANPS.Shared.DTOs.Identidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Auth.Claims;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/identidades")]
    [ApiController]
    [Authorize]
    public class IdentidadesController : Code.Controllers.AuthController
    {
        public IdentidadesController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        [HttpGet]
        [Route("usuarios")]
        [SwaggerOperation(Tags = ["Identidades"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> ObterUsuarios()
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Identidades.ObterOperadores(this.ClienteID, Sessao.ClasseDeAcesso);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Obter<object>("Operadores"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [Route("checarusername")]
        [SwaggerOperation(Tags = ["Identidades"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> ValidarUsernameUnico([FromQuery, Requerido] string Username, [FromQuery] int IgnorarParaID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Identidades.ValidarUsernameUnico(this.ClienteID, Username, IgnorarParaID);

                var ModelFact = new ModelFactory();
                ModelFact.AdicionarDTO("Verificacao", new EnumInfo<ExclusividadesUsername>(Ret));

                return await ResponseOk(ModelFact.ObterModelMap());


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpPost]
        [Route("usuario")]
        [SwaggerOperation(Tags = ["Identidades"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Permissao("gerenciar_usuarios")]
        public async Task<IProtocolo<IObjetoDinamico>> AdicionarUsuario(UsuarioParams Params)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Identidades.AdicionarUsuario(Params.ToDTO(this.ClienteID));
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory();
                ModelFact.SetRoot(Ret.Retorno);

                return await ResponseCriado(ModelFact.ObterModelMap());


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpPut]
        [Route("usuario/{UsuarioID:int}")]
        [SwaggerOperation(Tags = ["Identidades"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Permissao("gerenciar_usuarios")]
        public async Task<IProtocolo<IObjetoDinamico>> AlterarUsuario([FromRoute] int UsuarioID, UsuarioParams Params)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Identidades.AlterarUsuario(Params.ToDTO(this.ClienteID, UsuarioID), Sessao.Operador.RegistroID, Sessao.ClasseDeAcesso);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Operador"));

                return await ResponseCriado(ModelFact.ObterModelMap());


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [Route("usuario/{UsuarioID:int}")]
        [SwaggerOperation(Tags = ["Identidades"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
        public async Task<IProtocolo<IObjetoDinamico>> ObterUsuario([FromRoute] int UsuarioID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Identidades.ObterUsuario(this.ClienteID, UsuarioID);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Operador"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [Route("usuario/{UsuarioID:int}/senha/reset")]
        [SwaggerOperation(Tags = ["Identidades"])]
        [ResponseCodes<IProtocolo<Done>>(200, 400, 401)]
        public async Task<IProtocolo<Done>> ResetSenha([FromRoute] int UsuarioID)
        {

            if (!GarantirSessao<Done>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Identidades.ResetSenha(UsuarioID, Sessao.Operador.RegistroID, Sessao.ClienteID);
                if (!Ret) return await ResponseErro<Done>(Ret.Exception);

                return await ResponseOk(new Done());

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

    }
}
