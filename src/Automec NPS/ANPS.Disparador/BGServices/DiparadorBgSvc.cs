using ANPS.Data;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Shared.Conectores;
using Microsoft.Extensions.Hosting;
using Pnukee.Framework.Net.Data.BD;
using Serilog;


namespace ANPS.Disparador.BGServices
{
    internal class DiparadorBgSvc : IHostedService
    {
        private readonly Configs.Configs _Configs;
        private readonly ConectoresFactory _ConexoesFactory;
        private bool _Iniciado;
        private DateTime _ProximaNotificacao = DateTime.Now;

        public DiparadorBgSvc(Configs.Configs Configs, ConectoresFactory ConexoesFactory, ILogger Logger)
        {
            _Configs = Configs;
            _ConexoesFactory = ConexoesFactory;
            this.Log = Logger.CriarContexto("DisparadorBgSvc");

            this.Conectores = ConexoesFactory.ObterConectores();
            this.BDConector = Conectores.BDConector;
            this.DServices = new DataServices(Logger, this.Conectores);

        }

        private DataServices DServices { get; }

        private BDConector BDConector { get; }

        private Conectores Conectores { get; }

        private ILogger Log { get; }


        public Task StartAsync(CancellationToken CancelToken)
        {
            if (_Iniciado) return Task.CompletedTask;

            new Thread(this.Runner)
            {
                Name = "Svc Thread"
            }.Start(CancelToken);

            return Task.CompletedTask;

        }

        private void Runner(object Obj)
        {
            var CTk = (CancellationToken)Obj;

            while (true)
            {

                try
                {
                    if (CTk.IsCancellationRequested) break;
                }
                catch (OperationCanceledException)
                {
                    //Esperado
                }

                ProcessarDisparos().GetAwaiter().GetResult();
                Thread.Sleep(_Configs.Disparos.HeartBeat);
            }


            Log.Information("Serviço finalizando");
            _Iniciado = false;

        }

        private async Task ProcessarDisparos()
        {

            var Envios = await DServices.Campanhas.ObterDisparosPendentes().IgnoreCtx();
            if (!Envios.Any())
            {
                if (DateTime.Now < _ProximaNotificacao) return;
                Log.Information("Nenhuma disparo nos últimos {Delay} minutos", _Configs.Disparos.NotificacaoDelayMins);
                _ProximaNotificacao = DateTime.Now.AddMinutes(_Configs.Disparos.NotificacaoDelayMins);
                return;
            }

            Log.Information("Iniciando processamento dos disparos");
            Log.Information("Há {EnviosCount} envios para despachar", Envios.Length);

            var Disparador = new Dispatcher.Disparador(_Configs, this.DServices, this.Log);
            await Disparador.EfetuarDisparos(Envios).IgnoreCtx();
            await DServices.Campanhas.SetarDisparosDisparados(Envios.Select(X => X.DisparoID).Distinct().ToArray());

            _ProximaNotificacao = DateTime.Now.AddMinutes(_Configs.Disparos.NotificacaoDelayMins);

        }


        public Task StopAsync(CancellationToken CancelToken)
        {
            return Task.CompletedTask;
        }



    }
}
