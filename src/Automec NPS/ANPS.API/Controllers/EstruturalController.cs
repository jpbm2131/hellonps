using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers
{
    [Produces("application/json")]
    [Route("v1/estrutural")]
    [ApiController]
    [Authorize]
    public class EstruturalController : Code.Controllers.AuthController
    {
        public EstruturalController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }
        [HttpPost]
        [Route("estabelecimento")]
        [SwaggerOperation(Tags = ["estabelecimentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<IObjetoDinamico>> AdicionarEstabelecimento([FromForm, Requerido] string Nome)
        {
            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.AdicionarEstabelecimento(this.ClienteID, Nome);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory();
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Estabelecimento"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }
        }

        [HttpGet]
        [Route("estabelecimentos")]
        [SwaggerOperation(Tags = ["estabelecimentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<IObjetoDinamico>> ObterEstabelecimentos([FromQuery] bool Escopado)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.ObterEstabelecimentos(this.ClienteID, this.Sessao.Operador.RegistroID, Escopado);

                var ModelFact = new ModelFactory();
                ModelFact.SetRoot(Ret.Obter<object>("Estabelecimentos"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [Route("estabelecimento/{EstabelecimentoID:int}/departamentos")]
        [SwaggerOperation(Tags = ["estabelecimentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<IObjetoDinamico>> ObterDepartamentos([FromRoute, RequeridoNonZero] int EstabelecimentoID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.ObterDepartamentos(this.ClienteID, EstabelecimentoID);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory();
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Departamentos"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpGet]
        [Route("departamento/{DepartamentoID:int}")]
        [SwaggerOperation(Tags = ["estabelecimentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<IObjetoDinamico>> ObterDepartamento([FromRoute, RequeridoNonZero] int DepartamentoID)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.ObterDepartamento(this.ClienteID, DepartamentoID);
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


        [HttpPut]
        [Route("estabelecimento/{EstabelecimentoID:int}")]
        [SwaggerOperation(Tags = ["estabelecimentos"])]
        [ResponseCodes<IProtocolo<Done>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<Done>> Alterarestabelecimento([FromRoute, RequeridoNonZero] int EstabelecimentoID, [FromForm, Requerido] string Nome)
        {
            if (!GarantirSessao<Done>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.AlterarEstabelecimento(this.ClienteID, EstabelecimentoID, Nome);
                if (!Ret) return await ResponseErro<Done>(Ret.Exception);

                return await ResponseOk(new Done());


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }


        }

        [HttpPost]
        [Route("estabelecimento/{EstabelecimentoID:int}/departamento")]
        [SwaggerOperation(Tags = ["Departamentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<IObjetoDinamico>> AdicionarDepartamento([FromRoute, RequeridoNonZero] int EstabelecimentoID, [FromForm, Requerido] string Nome)
        {

            if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.AdicionarDepartamento(this.ClienteID, EstabelecimentoID, Nome);
                if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

                var ModelFact = new ModelFactory();
                ModelFact.SetRoot(Ret.Retorno.Obter<object>("Departamento"));

                return await ResponseOk(ModelFact.ObterModelMap(true));


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }


        [HttpPut]
        [Route("estabelecimento/{EstabelecimentoID:int}/departamento/{DepartamentoID:int}")]
        [SwaggerOperation(Tags = ["Departamentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IProtocolo<Done>> AlterarDepartamento([FromRoute, RequeridoNonZero] int EstabelecimentoID, [FromRoute, RequeridoNonZero] int DepartamentoID, [FromForm, Requerido] string Nome)
        {

            if (!GarantirSessao<Done>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.AlterarDepartamento(this.ClienteID, EstabelecimentoID, DepartamentoID, Nome);
                if (!Ret) return await ResponseErro<Done>(Ret.Exception);

                return await ResponseOk(new Done());


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpPost]
        [Route("departamento/{DepartamentoID:int}/usuario/{UsuarioID:int}/{TipoAssociacao}")]
        [SwaggerOperation(Tags = ["Departamentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        public async Task<IProtocolo<Done>> AssociarUsuario([FromRoute, RequeridoNonZero] int DepartamentoID, [FromRoute, RequeridoNonZero] int UsuarioID, [Requerido] string TipoAssociacao)
        {

            if (!GarantirSessao<Done>(out var ExRet)) return await ExRet;

            try
            {
                var EhGestor = TipoAssociacao.ToUpperInvariant() == "GESTOR";
                var Ret = await Sistema.Services.Estrutural.AssociarUsuario(this.ClienteID, DepartamentoID, UsuarioID, EhGestor);
                if (!Ret) return await ResponseErro<Done>(Ret.Exception);

                return await ResponseOk(new Done());


            }
            catch (Exception Ex)
            {
                NotificarException(Ex);
                throw;
            }

        }

        [HttpDelete]
        [Route("departamento/{DepartamentoID:int}/usuario/{UsuarioID:int}")]
        [SwaggerOperation(Tags = ["Departamentos"])]
        [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
        public async Task<IProtocolo<Done>> DesassociarUsuario([FromRoute, RequeridoNonZero] int DepartamentoID, [FromRoute, RequeridoNonZero] int UsuarioID)
        {

            if (!GarantirSessao<Done>(out var ExRet)) return await ExRet;

            try
            {
                var Ret = await Sistema.Services.Estrutural.DesassociarUsuario(this.ClienteID, DepartamentoID, UsuarioID);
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
