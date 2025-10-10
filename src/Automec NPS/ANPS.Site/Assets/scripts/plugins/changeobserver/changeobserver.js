
const ChangeObserver = function ($, ContainerSelector, EdicaoCallBack) {

    let _Ativo = false;
    let _Observer = null;
    const _Listerners = [];
    const _El = $(ContainerSelector)[0];

    let _CallBack = EdicaoCallBack;

    const Me = {
        Init: () => {

            const $El = $(ContainerSelector);

            if ($El.length === 0) {
                console.error('O seletor passado ao mutation observer não é um objeto válido.');
                return;
            } else if (!_El) {
                console.error('O seletor passado ao mutation observer deve abranger apenas um elemento container.');
                return;
            }

            Me.Monitorar();

        },
        Monitorar: () => {

            if (_Ativo) return;
            _Ativo = true;

            Me.MonitorarInputs();
            Me.MonitorarButtons();
            Me.MonitorarDomAttrs();

        },
        MonitorarInputs: () => {

            _El.querySelectorAll('input, textarea, select').forEach(El => {
                const Tipo = El.tagName.toLowerCase() === 'input' && El.type === 'checkbox' ? 'change' : 'input';
                const Fn = Me.NotificarAlteracaoEvento;
                El.addEventListener(Tipo, Fn);
                _Listerners.push({ El, Tipo, Fn });
            });

        },
        MonitorarButtons: () => {

            _El.querySelectorAll('button').forEach(El => {
                const Fn = Me.NotificarAlteracaoEvento;
                El.addEventListener('click', Fn);
                _Listerners.push({ El, Tipo: 'click', Fn });
            });
        },
        MonitorarDomAttrs: () => {

            _Observer = new MutationObserver(() => Me.NotificarAlteracaoMutation);
            _Observer.observe(_El, {
                childList: true,
                subtree: true,
                attributes: true
            });

        },
        Parar: () => {

            if (!_Ativo) return;

            _Ativo = false;

            // Remove listeners
            _Listerners.forEach(({ El, Tipo, Fn }) => El.removeEventListener(Tipo, Fn));
            _Listerners.length = 0;

            // Para o observer
            if (_Observer) _Observer.disconnect();
            _Observer = null;

        },
        AlterarCallBack: (CallBack) => {
            _CallBack = CallBack;
        },
        NotificarAlteracaoEvento: (E) => {

            if (!_Ativo) return;
            if (!_CallBack || typeof (_CallBack) === 'function');

            // ReSharper disable once VariableUsedInInnerScopeBeforeDeclared
            Me.DispararCallBack({
                observer: _MutationObserver,
                target: _El,
                tipo: 'evento',
                event: E
            });
        },
        NotificarAlteracaoMutation: (MutationList) => {

            // ReSharper disable once VariableUsedInInnerScopeBeforeDeclared
            Me.DispararCallBack({
                observer: _MutationObserver,
                target: _El,
                tipo: 'mutation',
                mutationList: MutationList
            });

        },
        DispararCallBack: (Params) => {

            if (!_Ativo) return;
            if (!_CallBack || typeof (_CallBack) !== 'function') {
                console.warn('O mutation observer não tem um callback válido associado.');
                return;
            };

            _CallBack(Params);
        }
    };

    // Retorno de Objeto
    const _MutationObserver = {
        Monitorar: Me.Monitorar,
        Parar: Me.Parar,
        AlterarCallBack: Me.AlterarCallBack
    };

    Me.Init();

    return _MutationObserver;
}
