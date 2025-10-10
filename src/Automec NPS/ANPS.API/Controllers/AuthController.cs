using System.ComponentModel.DataAnnotations;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using ANPS.Sistema.Sessao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;
using Swashbuckle.AspNetCore.Annotations;
using Models = ANPS.API.Code.Models.Auth;
namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/auth")]
    [ApiController]
    [Authorize]
    public class AuthController : Code.Controllers.AuthController
    {
        private readonly SessoesCache _SessoesCache;

        public AuthController(Sistema.Sistema Sistema, SessoesCache SessoesCache) : base(Sistema)
        {
            _SessoesCache = SessoesCache;
        }

        [HttpPost]
        [Route("login")]
        [SwaggerOperation(Tags = ["Auth"])]
        [ResponseCodes<IProtocolo<Models.Sessao>>(201, 400, 401)]
        [AllowAnonymous]
        public async Task<IProtocolo<Models.Sessao>> EfetuarLogin([FromForm, Requerido] string Usuario, [FromForm, Requerido, DataType(DataType.Password)] string Senha)
        {
            try
            {
                var Ret = await Sistema.Services.Auth.EfetuarLogin(Usuario, Senha, _SessoesCache).IgnoreCtx();
                if (!Ret) return await ResponseErro<Models.Sessao>(Ret.Exception);

                return await ResponseCriado(new Models.Sessao(Ret.Retorno));
            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }


        [HttpPatch]
        [Route("usuario/alterarsenha")]
        [SwaggerOperation(Tags = ["Auth"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [AllowAnonymous]
        public async Task<IProtocolo<IObjetoDinamico>> AlterarSenha([FromForm, Requerido, DataType(DataType.Password)] string Senha, [FromForm, Requerido, DataType(DataType.Password)] string Confirmacao)
        {
            try
            {
                var Ret = await Sistema.Services.Auth.AlterarSenha(Sessao.Operador.RegistroID, Senha, Confirmacao, Sessao.Token).IgnoreCtx();
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);


                var ModelFact = new ModelFactory(new ObjectModelDirector());
                ModelFact.SetRoot(new
                {
                    NovoToken = Ret.Retorno.Obter<string>("Token"),
                    expiracao = DateTime.Now.AddMinutes(Sistema.Configs.Auth.TTLSessaoMinutos)
                });

                return await ResponseOk(ModelFact.ObterModelMap(true));

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }


        [HttpPost]
        [Route("sessao/cliente")]
        [SwaggerOperation(Tags = ["Auth"])]
        [ResponseCodes<IProtocolo<Models.Sessao>>(200, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<Models.Sessao>> AlterarCliente([FromForm, RequeridoNonZero] int ClienteID)
        {
            try
            {
                if (ClienteID.Equals(this.Sessao.ClienteID)) return await ResponseOk(new Models.Sessao(this.Sessao));

                var Ret = await Sistema.Services.Auth.AlterarClienteAcesso(this.Sessao, ClienteID, _SessoesCache).IgnoreCtx();
                if (!Ret) return await ResponseErro<Models.Sessao>(Ret.Exception);

                return await ResponseCriado(new Models.Sessao(Ret.Retorno));
            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }
        }

        [HttpGet]
        [Route("escopos")]
        [SwaggerOperation(Tags = ["Auth"])]
        [ResponseCodes<IProtocolo<IReadOnlyObjetoNomeIndex[]>>(200, 400, 401)]
        public async Task<IProtocolo<IReadOnlyObjetoNomeIndex[]>> ObterEscoposDoOperador()
        {
            try
            {

                var Ret = await Sistema.Services.Auth.ObterEscoposDoOperador(this.Sessao.Operador.RegistroID).IgnoreCtx().IgnoreCtx();
                return await ResponseOk(Ret);

            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }
        }



    }
}
