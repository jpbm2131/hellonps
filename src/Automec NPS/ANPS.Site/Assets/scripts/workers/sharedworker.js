const INTERTABS_DEBUG = false;

let InterTabsTimers = [];
let InterTabsTimersAtivos = false;
let InterTabsActiveTimer = null;
let InterTabsLastPong = false;
let InterTabsPingerInstance = null;

const ChecarSeTimerExiste = (DataType, Obj) => {
    return Obj.Nome === DataType;
};

const InterTabsTrocarTimer = (curTabUID) => {

    const TimersAtivos = InterTabsTimers.filter(TimerObj => {
        if (TimerObj.TabUID === curTabUID) { clearInterval(TimerObj.timer); }
        return TimerObj.TabUID !== curTabUID;
    });

    InterTabsTimers = TimersAtivos;
    if (InterTabsTimers.length === 0) return null;

    return InterTabsTimers[InterTabsTimers.length - 1];
}



self.onconnect = (Ev) => {


    function Log() {

        if (!INTERTABS_DEBUG) return;
        console.log.apply('log', arguments);

    }

    const Pinger = function () {

        Log('Iniciando o Pinger');
        let PingTimer = null;

        function StartPinger() {
            let EmTrocaDeTimer = false;
            let FalhaDePongCount = 0;

            Log('Ligando Pinger');

            PingTimer = setInterval(() => {


                if (EmTrocaDeTimer) {
                    Log('Timer em troca, ignorando verificação de pong');
                    return;
                }

                if (InterTabsLastPong || (FalhaDePongCount > 0 && FalhaDePongCount <= 2)) {

                    if (FalhaDePongCount > 0) {
                        console.log(`Ping ${FalhaDePongCount} -`, InterTabsActiveTimer.TabUID);
                        FalhaDePongCount++;
                    } else {
                        Log('Ping -', InterTabsActiveTimer.TabUID);
                    }

                    InterTabsActiveTimer.Port.postMessage({
                        Evento: 'timerping',
                        TabUID: InterTabsActiveTimer.TabUID
                    });

                } else {

                    console.warn('Falha de Pong!');
                    if (FalhaDePongCount === 0) FalhaDePongCount++;

                    if (FalhaDePongCount <= 2) {
                        return;
                    }

                    FalhaDePongCount = 0;
                    EmTrocaDeTimer = true;

                    Log('Trocando o timer de aba');

                    const curTimer = InterTabsTrocarTimer(InterTabsActiveTimer.TabUID);

                    if (!curTimer) {
                        EmTrocaDeTimer = false;
                        console.log('Não há abas disponíveis para embendar o timer. Parando Pinger');
                        clearInterval(PingTimer);
                        InterTabsTimersAtivos = false;
                        return;
                    }

                    InterTabsActiveTimer = curTimer;
                    Log('Trocado o timer para a aba', curTimer.TabUID);
                    Log('Religando o timer da nova aba');

                    InterTabsActiveTimer.timer = setInterval(() => {
                        InterTabsActiveTimer.Port.postMessage({
                            Evento: 'timer',
                            Nome: curTimer.Nome
                        });
                    }, curTimer.Intervalo);

                    InterTabsLastPong = true;
                    EmTrocaDeTimer = false;

                    StopPinger();
                    InterTabsPingerInstance = new Pinger();
                    InterTabsPingerInstance.start();

                    return;


                }

                InterTabsLastPong = false;

            }, 5000);

            InterTabsTimersAtivos = true;
        }
        function StopPinger() {
            Log('Parando Pinger atual');
            if (PingTimer) clearInterval(PingTimer);
        }

        return {
            start: StartPinger,
            stop: StopPinger
        }
    }


    const [port] = Ev.ports;

    console.log('Nova Conexão');
    console.log('SDSW Timers', InterTabsTimers);
    console.log('SDSW Active Timer', InterTabsActiveTimer);

    port.onmessage = (MessageEvent) => {

        const { Evento, Data = {} } = MessageEvent.data;

        if (Evento === 'timerpong') {
            Log('Pong -', Data);
            InterTabsLastPong = true;
        }

        if (Evento === 'setInterval') {

            console.log('Nova chamada de setInterval de ', Data);

            const TimerIniciado = InterTabsTimers.some(ChecarSeTimerExiste.bind(null, Data.Nome));

            if (TimerIniciado) {

                Log('Um timer com o mesmo nome já foi iniciado');
                //Desliga os timers com o mesmo nome na col~eção
                InterTabsTimers.filter(TimerObj => {
                    if (TimerObj.Nome === Data.Nome) {
                        Log('Parando o Timer', TimerObj);
                        clearInterval(TimerObj.timer);
                    }
                });
            }

            Log('Verificando se existe uma timer da aba ', Data.TabUID);
            if (InterTabsTimers.some(x => x.TabUID === Data.TabUID)) {

                Log('Existe um timer para a ABA ', Data.TabUID);

                InterTabsActiveTimer = InterTabsTimers.filter(x => x.TabUID === Data.TabUID)[0];

                Log('Ligando o Timer: ', InterTabsActiveTimer.timer);

                InterTabsActiveTimer.timer = setInterval(() => {
                    port.postMessage({
                        Evento: 'timer',
                        Nome: InterTabsActiveTimer.Nome
                    });
                }, InterTabsActiveTimer.Intervalo);

            } else {

                console.log('Não existe timer para a ABA', Data.TabUID);
                console.log('Criando e Ligando um novo Timer');

                //Cria o novo Timer
                const IntervalObj = setInterval(() => {
                    port.postMessage({
                        Evento: 'timer',
                        Nome: Data.Nome
                    });
                }, Data.Intervalo);

                //Adiciona o novo timer à coleção
                const NovoTimer = {
                    Nome: Data.Nome,
                    timer: IntervalObj,
                    Intervalo: Data.Intervalo,
                    TabUID: Data.TabUID,
                    Port: port
                };

                InterTabsTimers.push(NovoTimer);
                InterTabsActiveTimer = NovoTimer;

                console.log('Novo timer criado e bufferizado', NovoTimer);
                InterTabsLastPong = true;

            }

            Log('Coleção de Timers: ', InterTabsTimers);

            //if (!InterTabsTimersAtivos) {

            //}


            if (InterTabsPingerInstance) InterTabsPingerInstance.stop();

            InterTabsPingerInstance = new Pinger();
            InterTabsPingerInstance.start();


        }
        if (Evento === 'clearAllInterTabsTimers') {

            InterTabsTimers.forEach((T) => {
                clearInterval(T.timer);
            });

            port.postMessage({
                Evento
            });

            InterTabsTimers = [];
        }
    };
};