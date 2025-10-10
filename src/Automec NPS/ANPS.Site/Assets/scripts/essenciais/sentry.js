
window.sentryOnLoad = function () {

    Sentry.init({
        dsn: '@@SENTRY_DSN@@',
        //attachStacktrace: true,
        beforeSend(event) {
            if (!navigator.onLine) return null;

            //if (event.stacktrace?.frames?.length) {
            return event;
            //} else {
            //    return null;
            //}
        }
    });

    console.log('Sentry Carregado');

    Sentry.addEventProcessor((Evento, hit) => {

        console.log(hit);
        const FullstorySessionUrl = window.FS?.getCurrentSessionURL?.(true);
        Evento.contexts = {
            ...(Evento.contexts || {}),
            fullstory: FullstorySessionUrl
        }
        Evento.extra = {
            ...(Evento.extra || {}),
            FullstorySessionUrl
        }
        return Evento;
    });

};


const Log = (() => {

    let _Vars;
    let _Ctxs;

    let _Global_Vars;
    let _Global_Ctxs;

    let _LogRet = {};

    const Me = {
        Information: (Mensagem) => {

            console.log('[Sentry] ' + Mensagem);
            Me.EnviarLog(Mensagem, 'info');
        },
        Warning: (Mensagem) => {
            console.log('[Sentry] ' + Mensagem);
            Me.EnviarLog(Mensagem, 'warning');
        },
        Erro: (ErroOuMensagem) => {


            if (ErroOuMensagem instanceof Error) {
                console.error('[Sentry] ', ErroOuMensagem);
                Me.EnviarErro(ErroOuMensagem, 'error');
            } else {
                console.error('[Sentry] ' + ErroOuMensagem);
                Me.EnviarLog(ErroOuMensagem.toString(), 'error');
            }

        },
        Fatal: (ErroOuMensagem) => {

            if (ErroOuMensagem instanceof Error) {
                console.error('[Sentry] ', ErroOuMensagem);
                Me.EnviarErro(ErroOuMensagem, 'fatal');
            } else {
                console.error('[Sentry] ' + ErroOuMensagem);
                Me.EnviarLog(ErroOuMensagem.toString(), 'fatal');
            }

        },
        AddVar: (Nome, Valor) => {
            if (!_Vars) _Vars = [];
            _Vars.push({ Nome, Valor });
            return _LogRet;
        },
        AddContexto: (Nome, Valor) => {

            if (!_Ctxs) _Ctxs = [];
            _Ctxs.push({ Nome, Valor });
            return _LogRet;
        },
        EnviarErro: (Erro, Level) => {

            Sentry.captureException(Erro, (scope) => {

                scope.clear();
                scope.setLevel(Level);

                if (!!_Vars) {
                    _Vars.forEach((o) => {
                        scope.setTag(o.Nome, o.Valor);
                    });
                }

                if (!!_Ctxs) {
                    _Ctxs.forEach((o) => {
                        scope.setContext(o.Nome, o.Valor);
                    });
                }

                _Ctxs = null;
                _Vars = null;

                return scope;


            });
        },
        EnviarLog: (Mensagem, Level) => {

            Sentry.captureMessage(Mensagem, (scope) => {

                scope.clear();
                scope.setLevel(Level);

                if (!!_Vars) {
                    _Vars.forEach((o) => {
                        scope.setTag(o.Nome, o.Valor);
                    });
                }

                if (!!_Ctxs) {
                    _Ctxs.forEach((o) => {
                        scope.setContext(o.Nome, o.Valor);
                    });
                }


                _Ctxs = null;
                _Vars = null;

                return scope;


            });
        },
        SetarVars: (Nome, Valor) => {

            if (!_Global_Vars) _Global_Vars = [];
            _Global_Vars.push({ Nome, Valor });
        },
        SetarContexto: (Nome, Valor) => {

            if (!_Global_Ctxs) _Global_Ctxs = [];
            _Global_Ctxs.push({ Nome, Valor });
        }

    }

    _LogRet = {

        SetarVars: Me.SetarVars,
        SetarContexto: Me.SetarContexto,
        AddVar: Me.AddVar,
        CriarContexto: Me.AddContexto,
        Information: Me.Information,
        Warning: Me.Warning,
        Error: Me.Erro,
        Fatal: Me.Fatal

    }

    return _LogRet;

})();