using ANPS.Lib.Bases;
using ANPS.Lib.Loggers;

namespace ANPS.API.Code.Controllers
{
    public class APPController : APPControllerBase
    {
        public APPController(Sistema.Sistema Sistema) : base(Sistema.Logger)
        {
            this.Sistema = Sistema;
        }



        protected Sistema.Sistema Sistema { get; }

        protected void NotificarException(Exception Ex)
        {
            Log.AddVar("EndPoint", this.CurRequestPath).ToError(Ex, "Ocorreu um erro inesperado no endpoint.");

            var Mensagem = "Ocorreu um erro inesperado no endpoint.";

            Mensagem += $"\nEx: {Ex.Message}";
            Mensagem += $"\nTrackID: {this.CurTrackID ?? "N/D"}";
            Mensagem += $"\nEndPoint: {this.CurRequestPath}";
            Mensagem += $"\nAplicação: {this.GetType().Assembly.GetName().Name}";

            //Sistema.MsgGateways.Telegram.EnviarNotificacao(Mensagem, "Erro Inesperado", SD.Sistema.Gateways.TelegramGateway.Criticidades.FATAL).CallAsync(Log);

        }
    }
}
