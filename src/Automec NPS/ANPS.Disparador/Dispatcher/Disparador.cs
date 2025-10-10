using ANPS.Data;
using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using Pnukee.Framework.Net.Web;
using Serilog;

namespace ANPS.Disparador.Dispatcher
{
    internal class Disparador
    {
        private readonly Configs.Configs _Configs;
        public DataServices DServices { get; }
        public ILogger Log { get; }

        public Disparador(Configs.Configs Configs, DataServices DServices, ILogger Logger)
        {
            _Configs = Configs;
            this.DServices = DServices;
            this.Log = Logger.CriarContexto("Disparador");
            this.Skeleton = new SkeletonObj();
        }

        private SkeletonObj Skeleton { get; }

        private class SkeletonObj : SkeletonBase
        {
            public DisparoReg[] Disparos { get; set; }
            public CampanhaReg[] Campanhas { get; set; }
            public ClienteMetaData[] Clientes { get; set; }
            public (int ClienteID, int DepartamentoID)[] ClienteDeptMap { get; set; }
        }

        public async Task EfetuarDisparos(EnvioReg[] Envios)
        {

            Skeleton.Disparos = await DServices.Campanhas.ObterDisparosPelosIDs(Envios.Select(X => X.DisparoID).ToArray()).IgnoreCtx();
            Skeleton.Campanhas = await DServices.Campanhas.ObterCampanhasPelosIDs(Skeleton.Disparos.Select(X => X.CampanhaID).Distinct().ToArray()).IgnoreCtx();
            Skeleton.Clientes = await DServices.Identidades.ObterClientesMetaDataPelosDepartamentosIDs(Skeleton.Campanhas.Select(X => X.DepartamentoID).Distinct().ToArray()).IgnoreCtx();
            Skeleton.ClienteDeptMap = await DServices.Identidades.ObterClientesDptoMap(Skeleton.Campanhas.Select(X => X.DepartamentoID).Distinct().ToArray());

            var ErrosCount = 0;
            var EnviosCount = 0;


            foreach (var Envio in Envios)
            {
                var OK = await EfetuarDisparo(Envio).IgnoreCtx();
                if (OK)
                {
                    EnviosCount++;
                }
                else
                {
                    ErrosCount++;
                }
            }


            if (ErrosCount > 0)
            {
                Log.Warning("Envio terminado: Total: {Total} / Enviados: {Enviados} / Erros: {Erros}", EnviosCount + ErrosCount, EnviosCount, ErrosCount);
            }
            else
            {
                Log.Warning("Envio terminado: Total: {Total} / Enviados: {Enviados} / Sem Erros!", EnviosCount, EnviosCount);
            }

        }

        private Task<RetOk> EfetuarDisparo(EnvioReg Envio)
        {

            var Disparo = Skeleton.Disparos.FirstOrDefault(X => X.RegistroID.Equals(Envio.DisparoID));
            var Campanha = Skeleton.Campanhas.FirstOrDefault(X => X.RegistroID.Equals(Disparo!.CampanhaID));

            var ClienteID = Skeleton.ClienteDeptMap.FirstOrDefault(X => X.DepartamentoID.Equals(Campanha.DepartamentoID)).ClienteID;
            var Cliente = Skeleton.Clientes.FirstOrDefault(X => X.RegistroID.Equals(ClienteID));

            Serilog.Log.Information("Enviando para {Envio} da campanha {campanha} do cliente {Cliente}", Envio.Destino, Campanha!.ToString(), Cliente.ToString());

            return EfetuarRequisicao(Envio, Campanha, Disparo, Cliente).IgnoreCtx();
        }

        private async Task<RetOk> EfetuarRequisicao(EnvioReg Envio, CampanhaReg Campanha, DisparoReg Disparo, ClienteMetaData Cliente)
        {
            var Data = ObterJsonRequest(Envio, Campanha, Disparo);

            var Url = new Uri(_Configs.Disparos.OmniSendUrl);

            var RQ = new JsonRequestInfo(Url, HttpPostMetodos.POST, Data);
            RQ.Headers.Add("authorization", "token " + Cliente.OmniToken);
            var Ret = await RQ.PostAsync();

            if (!Ret)
            {
                await RegistrarErro(Envio, Ret.Exception).IgnoreCtx();
                Log.Error(Ret.Exception, "Ocorreu um erro no envio do numero {Numero} / Campanha {Campanha} / Cliente {Cliente}", Envio.Destino, Campanha.ToString(), Cliente.ToString());
                return new RetOk(Ret.Exception);
            }

            if (!await EnsureRetorno(Ret.Retorno, Envio).IgnoreCtx())
            {
                Log.Error("Ocorreu um erro no envio do numero {Numero} / Campanha {Campanha} / Cliente {Cliente}", Envio.Destino, Campanha.ToString(), Cliente.ToString());
                return new RetOk(new InvalidOperationException("A API do Omnichannel retornou uma resposta de erro"));
            }

            await AtualizarInfoEnvio(Ret.Retorno, Envio, Disparo);
            Log.Information("Envio Ok para {Telefone}", Envio.Destino);

            return new RetOk();

        }

        private Task AtualizarInfoEnvio(string RetornoAPI, EnvioReg Envio, DisparoReg Disparo)
        {
            var Proto = "Indisponivel";

            var J = JObject.Parse(RetornoAPI);
            Proto = J["data"]["respostaSMS"].Value<string>("protocol");

            return DServices.Campanhas.RegistrarEnvioDisparado(Envio.RegistroID, Proto);
        }

        private async Task<bool> EnsureRetorno(string Retorno, EnvioReg Envio)
        {
            var ErroMensagem = string.Empty;
            Exception ExBuffer = null;


            try
            {
                var JRet = JObject.Parse(Retorno);
                if (JRet.Value<string>("type") == "ERROR") ErroMensagem = $"[{JRet.Value<int>("status")}] - {JRet.Value<string>("data")}";
            }
            catch (Exception Ex)
            {
                ErroMensagem = "O parseamento do retorno não pôde ser feito";
                ExBuffer = Ex;
            }

            if (ErroMensagem.Length > 0)
            {

                var T1 = DServices.Campanhas.RegistrarErroEnvio(Envio.RegistroID, ErroMensagem);
                var T2 = DServices.Campanhas.IncrementarContadorErroDisparo(Envio.DisparoID);

                await Task.WhenAll(T1, T2).IgnoreCtx();

                if (ExBuffer is not null)
                {
                    Log.Error(ExBuffer, ErroMensagem);
                }
                else
                {
                    Log.Error(ErroMensagem);
                }

                return false;
            }

            return true;
        }

        private Task RegistrarErro(EnvioReg Envio, Exception Exception)
        {
            var ErroMensagem = $"{Exception.Message}";
            if (Exception is RequestException REx)
            {
                try
                {
                    var JErro = JObject.Parse(REx.RespostaDeErro);
                    ErroMensagem = $"[{REx.Status}] - {JErro.Value<string>("data")}";
                }
                catch (Exception)
                {
                    ErroMensagem = $"[{REx.Status}] - {REx.RespostaDeErro}";
                }



            }

            DServices.Campanhas.RegistrarErroEnvio(Envio.RegistroID, ErroMensagem).IgnoreCtx();
            DServices.Campanhas.IncrementarContadorErroDisparo(Envio.DisparoID).IgnoreCtx();

            return Task.CompletedTask;
        }

        private string ObterJsonRequest(EnvioReg Envio, CampanhaReg Campanha, DisparoReg Disparo)
        {

            var Variaveis = new Variaveis();

            var Idx = 0;

            if (Envio.Variaveis.SafeAny())
            {
                Variaveis.Mensagem = new Dictionary<string, string>();
                var Vars = Envio.Variaveis.Split(",");

                foreach (var Variavel in Vars)
                {
                    Idx++;
                    Variaveis.Mensagem.Add($"additionalProp{Idx}", Variavel);
                }

            }

            var RQObj = new Request()
            {
                TemplateId = JObject.Parse(Disparo.MetaDataCanal).Value<string>("TemplateID"),
                Agendamento = Disparo.Agendamento,
                NaoUtiliarLegacyMode = true,
                Telefone = Envio.Destino,
                Vip = true,
                Tag = Envio.RegistroID.ToString(),
                Variaveis = Variaveis,
                cta = PesquisaCodeHelper.GerarCodigo(Envio.RegistroID)
            };

            return JsonConvert.SerializeObject(RQObj);

        }
    }

    public class Request
    {
        public string TemplateId { get; set; }
        public bool NaoUtiliarLegacyMode { get; set; }
        public string Telefone { get; set; }
        public bool Vip { get; set; }
        public DateTime Agendamento { get; set; }
        public Variaveis Variaveis { get; set; }
        public string Tag { get; set; }
        public string cta { get; set; }
    }

    public class Variaveis
    {
        public Dictionary<string, string> Mensagem { get; set; }
    }

}