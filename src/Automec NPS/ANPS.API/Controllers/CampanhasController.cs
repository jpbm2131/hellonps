using ANPS.API.Code.Params.Campanhas;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Models;
using ANPS.Lib.Rest;
using ANPS.Lib.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Swashbuckle.AspNetCore.Annotations;

namespace ANPS.API.Controllers;

[Produces("application/json")]
[Route("v1/campanhas")]
[ApiController]
[Authorize]
public class CampanhasController : Code.Controllers.AuthController
{
    public CampanhasController(Sistema.Sistema Sistema) : base(Sistema)
    {
    }

    [HttpGet]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico>>(200, 400, 401)]
    public async Task<IProtocolo<IObjetoDinamico>> ObterCampanhas()
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {
            var Ret = await Sistema.Services.Campanhas.ObterCampanhas(this.ClienteID, this.Sessao.UsuarioID);
            if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

            var ModelFact = new ModelFactory(new ObjectModelDirector());
            ModelFact.SetRoot(Ret.Retorno.Obter<object>("Campanhas"));

            return await ResponseOk(ModelFact.ObterModelMap(true));


        }
        catch (Exception Ex)
        {
            NotificarException(Ex);
            throw;
        }

    }

    [HttpPost]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
    [Route("campanha")]
    public async Task<IProtocolo<IObjetoDinamico>> CriarCampanha(NovaCampanhaParams Params)
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {
            var Ret = await Sistema.Services.Campanhas.CriarCampanha(Params.ToDTO(this.ClienteID, this.Sessao.Operador.RegistroID));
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

    [HttpGet]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico>>(201, 400, 401)]
    [Route("campanha/{CampanhaID:int}")]
    public async Task<IProtocolo<IObjetoDinamico>> ObterCampanha([FromRoute] int CampanhaID)
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {
            var Ret = await Sistema.Services.Campanhas.ObterCampanha(CampanhaID, ClienteID);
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

    [HttpGet]
    [Route("whatsapp/templates")]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico[]>>(200, 400, 401)]
    public async Task<IProtocolo<IObjetoDinamico>> ObterTemplatesWpp([SwaggerIgnore] bool IgnorarCache = false)
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {
            var Ret = await Sistema.Services.Campanhas.ObterTemplatesWhatsApp(Sessao.ClienteID, IgnorarCache);
            if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

            var ModelFact = new ModelFactory();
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
    [Route("whatsapp/disparos/analisar")]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico[]>>(200, 400, 401)]
    public async Task<IProtocolo<IObjetoDinamico>> AnalisarDisparoWPP(AnaliseWPPParams Params)
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {

            var Ret = await Sistema.Services.Campanhas.AnalisarDisparoWPP(Sessao.ClienteID, Params.ArquivoDados, Params.TipoArquivo, Params.TemplateID);
            if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

            var ModelFact = new ModelFactory();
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
    [Route("whatsapp/disparos")]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico[]>>(200, 400, 401)]
    public async Task<IProtocolo<IObjetoDinamico>> CriarDisparos(NovosDisparosParams Params)
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {

            var Ret = await Sistema.Services.Campanhas.CriarDisparoWPP(Sessao.ClienteID, Sessao.Operador.RegistroID, Params.Disparos, Params.CampanhaID, Params.TemplateID, Params.Agendamento.OuNow());
            if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

            var ModelFact = new ModelFactory();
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
    [Route("whatsapp/disparo/{DisparoID}")]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<IObjetoDinamico[]>>(200, 400, 401)]
    public async Task<IProtocolo<IObjetoDinamico>> ObterEnvios([FromRoute] int DisparoID, [FromQuery] int Pagina)
    {

        if (!GarantirSessao<IObjetoDinamico>(out var ExRet)) return await ExRet;

        try
        {

            var Ret = await Sistema.Services.Campanhas.ObterEnviosDoDisparo(Sessao.ClienteID, DisparoID, Pagina);
            if (!Ret) return await ResponseErro<IObjetoDinamico>(Ret.Exception);

            var ModelFact = new ModelFactory();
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
    [Route("campanha/{CampanhaID:int}/gatilhos")]
    [SwaggerOperation(Tags = ["Campanhas"])]
    [ResponseCodes<IProtocolo<Done[]>>(200, 400, 401)]
    public async Task<IProtocolo<Done>> AtualizarGatilhos([FromRoute] int CampanhaID)
    {

        if (!GarantirSessao<Done>(out var ExRet)) return await ExRet;

        try
        {

            using var Reader = new StreamReader(Request.Body);
            var Body = await Reader.ReadToEndAsync();

            var JGatilhos = JToken.Parse(Body);

            var Ret = await Sistema.Services.Campanhas.AtualizarGatilhos(CampanhaID, Sessao.ClienteID, JGatilhos);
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