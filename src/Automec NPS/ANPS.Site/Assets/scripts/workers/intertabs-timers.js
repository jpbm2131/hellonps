
const InterTabsTimers = function () {

    let _EhShared = false;

    let _SDWorker = null;
    let _Callback = null;

    let _TabUID = sessionStorage.getItem('tabuid');

    if (!_TabUID) {

        _TabUID = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g,
            (c) => {
                const r = Math.random() * 16 | 0, v = c === 'x' ? r : (r & 0x3 | 0x8);
                return v.toString(16);
            });

        sessionStorage.setItem('tabuid', _TabUID);
    }

    let _EventosTrigger = ['timer', 'timerping', 'clearAllTimers'];

    const Me = {
        InitTimer: (Intervalo, Nome) => {
            if (!_SDWorker) {
                return;
            }

            if (!Intervalo || isNaN(Intervalo) || Intervalo <= 0) throw new Error('O intervalo não pode ser menor ou igual a zero');
            if (!Nome) throw new Error('O nome do timer deve ser especificado');

            if (_EhShared) {
                _SDWorker.port.postMessage({ Evento: 'setInterval', Data: { Intervalo, Nome, TabUID: _TabUID } });
            } else {
                _SDWorker.postMessage({ Evento: 'setInterval', Data: { Intervalo, Nome, TabUID: _TabUID } });
            }

        },
        CancelarTodosOsTimers: () => {
            if (!_SDWorker) {
                return;
            }
            if (_EhShared) {
                _SDWorker.port.postMessage({ Evento: 'clearAllTimers' });
            } else {
                _SDWorker.postMessage({ Evento: 'clearAllTimers' });
            }


        },
        Dispose() {
            if (!_SDWorker) {
                return;
            }

            this.CancelarTodosOsTimers();
            //_SDWorker.port.postMessage({ type: 'cmd', action: 'finalizar' });
        },
        CallEventCallback(e) {

            //console.log('Evento: ', e.data);

            if (!_EventosTrigger.some(x => x === e.data.Evento)) return;

            //KEEP ALIVE, o SharedWorker trocará o timer caso o pong não seja efetuado.
            if (e.data.Evento === 'timerping' && e.data.TabUID === _TabUID) {

                if (_EhShared) {
                    _SDWorker.port.postMessage({ Evento: 'timerpong', Data: _TabUID });
                } else {
                    _SDWorker.postMessage({ Evento: 'timerpong', Data: _TabUID });
                }

            } else if (e.data.Evento === 'timerping') {
                console.warn('Ping para', e.data.TabUID, _TabUID);
            } else if (e.data.Evento === 'timer') {
                if (_Callback) { _Callback.call(null, e.data); };
            }
        },
        OnTimer: (Callback) => {
            if (typeof (Callback) !== 'function') throw new Error('Somente functions podem ser atribuídas como callback');
            _Callback = Callback;
        }
    }

    if (window.SharedWorker) {

        _EhShared = true;

        _SDWorker = new SharedWorker('/assets/scripts/workers/sharedworker.js?v=1', { name: "SDWorker" });

        this.events = {};

        _SDWorker.port.start();

        _SDWorker.port.addEventListener('message', Me.CallEventCallback, false);
        _SDWorker.port.addEventListener('error', () => this.callEventCallback('error'), false);

        console.log('Shared Worker Timer Criado');

    } else {

        if (window.Worker) {

            _SDWorker = new Worker('/assets/scripts/workers/worker.js?v=1.33', { name: "SDWorker" });

            _SDWorker.addEventListener('message', Me.CallEventCallback, false);
            _SDWorker.addEventListener('error', () => this.callEventCallback('error'), false);

            console.log('Worker Timer Criado');
        }

    }

    if (!_SDWorker) NotificarErro('O navegador não suporta o mecanismo de WebWorker');
    function NotificarErro(Erro) {
        console.error(Erro);
    }

    return {
        InitTimer: Me.InitTimer,
        CancelarTodosOsTimers: Me.CancelarTodosOsTimers,
        Dispose: Me.Dispose,
        OnTimer: Me.OnTimer
    }

    //on(EventName, Callback) {
    //    // Record events and callbacks to listen on
    //    this.events[EventName] = Callback;
    //}
}