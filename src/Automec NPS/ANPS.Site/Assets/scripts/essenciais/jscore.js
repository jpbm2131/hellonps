/*jshint esversion: 6 */

window.JSCore = (function ($) {

    const Binders = [];
    const LogsParaManter = ['warn', 'error'];

    const ConsoleBuffer = [];
    const _IsDebugMode = window.appConfigs?.inDebugMode || true;

    //Usado para Humanizar
    const _NumRanges = [
        { Divisor: 1e18, Sufixo: 'E' },
        { Divisor: 1e15, Sufixo: 'P' },
        { Divisor: 1e12, Sufixo: 'T' },
        { Divisor: 1e9, Sufixo: 'G' },
        { Divisor: 1e6, Sufixo: 'M' },
        { Divisor: 1e3, Sufixo: 'k' }
    ];

    function OffLog(LogsMantidos) {

        window.console = window.console || {};
        const Metodos = ['log', 'debug', 'warn', 'info', 'dir', 'dirxml', 'trace', 'profile'];
        Metodos.forEach((o) => {
            if (LogsMantidos.indexOf(o) === -1) {
                console[o] = function () {
                    ConsoleBuffer.push(arguments);
                };
            }
        });
    }

    if (_IsDebugMode) {
        console.warn('Debug Mode On');
    } else {
        OffLog(LogsParaManter);
    }

    function InDebugMode() {
        return window.appConfigs?.inDebugMode || _IsDebugMode;
    }
    //=========================================================
    //  PIPELINE
    //=========================================================
    const Pipeline = (() => {

        const Observers = [];

        const Me = {
            Acoplar: (Observer) => {

                if (!Observer) {
                    Logs.Erro('O Observer informado é nulo.');
                    return;
                }
                if (Observer.JSC_OBSERVER_KEYID) {
                    Logs.Warning('O Observer ' + Observer.JSC_OBSERVER_KEYID + ' já foi previamente registrado e não pode ser registrado novamente.');
                    return;
                }

                Observer.JSC_OBSERVER_KEYID = Utils.GUID();
                Observers.push(Observer);

            },
            Desacoplar: (Observer) => {

                if (!Observer) {
                    Logs.Erro('O Observer informado é nulo.');
                    return;
                }

                if (!Observer.JSC_OBSERVER_KEYID) {
                    Logs.Erro(Observer, 'O Observer não foi previamente acoplado');
                    return;
                }

                const Idx = Observers.findIndex(x => x.JSC_OBSERVER_KEYID === Observer.JSC_OBSERVER_KEYID);

                if (Idx === -1) {
                    Logs.Warning('Apesar do Observer ' + Observer.JSC_OBSERVER_KEYID + ' possuir uma key de obsevação, o mesmo não foi localizado na coleção para desacoplamento.');
                    return;
                }

                delete Observers[Idx].JSC_OBSERVER_KEYID;
                Observers.splice(Idx, 1);
            },
            Publicar: (Evento, Contexto, IsolarContexto = true) => {

                //O parâmetro IsolarContexto, cria um DeepCopy do contexto,
                //Que impede do contexto ser alterar pelos Observers, contudo,
                //Referencias contidas no contexto (como elementos html por exemplo) são perdidas.
                //Não isolar o contexto, permite que essas referências possam ser passadas, porém,
                //Não há garantia de que o contexto seja o original despachado, em outra palavras,
                //O contexto pode ser alterado pelos observers

                if (!Evento || Evento.toString().trim().length === 0) {
                    Log.Erro('[PIPELINE] - O evento não pode ser nulo ou vazio');
                }

                if (_IsDebugMode) {
                    const Ctx = (Contexto !== null && Contexto !== undefined) ? Contexto : 'Sem Contexto (Null)';
                    console.log(`[PIPELINE] - EVENTO: '${Evento.toLowerCase()}'`, ' | ', 'CONTEXTO: ', Ctx);
                }

                let JsonCtx = null;

                if (Contexto !== null && Contexto !== undefined && IsolarContexto) {
                    JsonCtx = JSON.stringify(Contexto);
                }
                Observers.forEach((o, i) => {

                    if (o.OnEvento && typeof (o.OnEvento) === 'function') {

                        if (JsonCtx) {
                            o.OnEvento(Evento.toLowerCase(), JSON.parse(JsonCtx));
                        } else {
                            if (Contexto !== null && Contexto !== undefined && !IsolarContexto) {
                                o.OnEvento(Evento.toLowerCase(), Contexto);
                            } else {
                                o.OnEvento(Evento.toLowerCase(), null);
                            }
                        }

                    } else {
                        if (_IsDebugMode) {
                            console.warn("[Pipeline] - O objeto não possui a interface publica 'OnEvento'", o);
                        }
                    }

                });

            }
        }

        return {
            Acoplar: Me.Acoplar,
            Desacoplar: Me.Desacoplar,
            Publicar: Me.Publicar
        }

    })();
    //=========================================================
    //  INICIALIZAÇÃO
    //=========================================================
    const Inicializacao = (() => {

        const Me = {
            ReadyFnBuffer: null,
            Init: () => {
                $().ready(CallFuncs);
            }
        };

        Me.Pronto = (fn) => {

            if (fn !== undefined && typeof fn === 'function') {
                if (!Me.ReadyFnBuffer) {
                    Me.ReadyFnBuffer = fn;
                } else {
                    if (!Array.isArray(Me.ReadyFnBuffer)) {
                        const currfn = Me.ReadyFnBuffer;
                        Me.ReadyFnBuffer = [currfn];
                    }
                    Me.ReadyFnBuffer.push(fn);
                }

            } else {
                if (!fn) {
                    throw new Error('A inicialização do JSCore requer uma função como parâmetro que não pode ser nulo.');
                } else {
                    throw new Error('A inicialização do JSCore requer um tipo function como parâmetro.');
                }
            }

        };


        function CallFuncs() {

            console.info('Inicializando componentes');

            const funcsArray = Me.ReadyFnBuffer;

            if (!funcsArray) {
                return;
            }


            if (Array.isArray(funcsArray)) {
                funcsArray.forEach((fn) => {
                    fn(window.JSCore, window.$);
                });
            } else {
                funcsArray(window.JSCore, window.$);
            }

            console.info('Componentes Inicializados');

        }

        return Me;

    })();
    //=========================================================
    //  API
    //=========================================================
    const API = (() => {

        const Me = {

            //Parametros:
            //versao: null | numero (Opcional);
            //endpoint: string      (Obrigatório)
            //mock: boolean         (Opcional)
            MontarEndpoint: function () {

                const Args = arguments;
                let versao = 0;
                let endPoint = Args[0];
                let Mock = false;

                if (typeof Args[0] === 'number') {
                    versao = Args[0];
                    endPoint = Args[1];
                }

                if (typeof Args[Args.length - 1] === 'boolean') {
                    Mock = Args[Args.length - 1];
                }

                let apiUrl = window.appConfigs.apis.apiUrl;

                if (Mock && _IsDebugMode) {
                    apiUrl = 'http://localhost:3001';
                }

                if (apiUrl.endsWith('/')) {
                    apiUrl = apiUrl.substring(0, apiUrl.length - 1);
                }
                if (endPoint.startsWith('/')) {
                    endPoint = endPoint.substring(1);
                }

                if (versao && versao > 0) {
                    return `${apiUrl}/v${versao}/${endPoint}`;
                }

                return `${apiUrl}/${endPoint}`;


            },
            DoFetch: (Url, TokenOrHeader, Params, StartCallBack, DoneCallBack, ContentType, Metodo, UseFormData) => {


                let ControlTag = null;

                if (StartCallBack && typeof StartCallBack === 'function') {
                    ControlTag = StartCallBack(Url, Params, Metodo);
                }

                const Headers = Me.ObterHeader(TokenOrHeader);

                const RequestOptions = {
                    method: Metodo,
                    headers: Headers,
                    mode: 'cors'
                };

                if (Metodo !== 'GET' && Metodo !== 'DELETE') {

                    if (ContentType !== 'multipart/form-data') {
                        Headers['Content-Type'] = ContentType;
                    }
                    RequestOptions.body = Me.ObterBody(Params, UseFormData, ContentType);

                }

                const request = new window.Request(Url, RequestOptions);

                let currentContent;
                let RequestError;
                let ResponseStatus;
                let Response;

                if (InDebugMode()) {
                    if (Headers.hasOwnProperty('x-sd-trackid')) {
                        console.log('Requisitando: ', Headers['x-sd-trackid'], request.url);
                    } else {
                        console.log('Requisitando: ', request.url);
                    }

                }

                let MainError;

                window.fetch(request)
                    .then((response) => {

                        RequestError = !response.ok;
                        ResponseStatus = response.status + response.statusText;
                        Response = response;

                        const ResponseContentType = response.headers.get('Content-Type');

                        if (ResponseContentType) {
                            if (ResponseContentType.startsWith('application/json') || ResponseContentType.startsWith('application/problem-')) {
                                currentContent = 'JSON';
                                return response.json();
                            } else if (ResponseContentType.startsWith('text/')) {
                                currentContent = 'TEXT';
                                return response.text();
                            } else {
                                currentContent = 'BYTES';
                                return response.blob();
                            }
                        }

                        currentContent = 'EMPTY';

                    }).then((data) => {

                        const Tipo = currentContent;

                        if (RequestError && InDebugMode() && data) {

                            const spacing = '5px';
                            const styles = `padding: 0 ${spacing}; background-color: #ccc; color: black;`;

                            if (currentContent !== 'BYTES') {
                                console.log(`%cResposta:`, styles, data);
                            } else {
                                console.log(`%cResposta:`, styles, '[BINARIO]');
                            }

                        }

                        try {

                            switch (currentContent) {
                                case 'BYTES':
                                    break;
                                case 'JSON':
                                    try {
                                        if (typeof data === 'string') {
                                            data = JSON.parse(data);
                                        }

                                        if (Object.prototype.hasOwnProperty.call(data, 'success')) {
                                            if (!data.success) {
                                                if (InDebugMode() && !RequestError) {
                                                    const spacing = '5px';
                                                    const styles = `padding: ${spacing}; background-color: orange; color: black;`;

                                                    console.log(`%cRequest bem sucedido, porém com retorno de insucesso pelo endpoint: ↓`, styles, data);
                                                }
                                                try {
                                                    if (window.Log) Log.CriarContexto('Resposta de Requisição', data).Error('Ocorreu um erro efetuando uma requisição');
                                                    DoneCallBack(false, data, ControlTag, Response);
                                                } catch (e) {
                                                    MainError = e;
                                                    throw e;
                                                }
                                                return;
                                            }
                                        }


                                    } catch (e) {

                                        if (InDebugMode()) {
                                            const spacing = '5px';
                                            const styles = `padding: ${spacing}; background-color: red; color: white;`;

                                            console.log(`%cRequest bem sucedido, porém com erro de parser do JSON: ↓`, styles);
                                            console.log(data);
                                        }

                                        try {
                                            const Ret = {
                                                type: 'ERROR',
                                                payload: {
                                                    error: 'Os dados retornados não puderam ser convertidos em um objeto devido a uma má formatação do JSON retornado.'
                                                }
                                            };
                                            DoneCallBack(false, Ret, ControlTag, Response);
                                        } catch (ex) {
                                            MainError = ex;
                                            throw ex;
                                        }

                                        return;
                                    }

                                    break;
                                default:
                                    break;
                            }
                            if (InDebugMode()) {
                                const spacing = '5px';

                                const BG = (RequestError) ? 'red' : 'green';
                                const MSG = (RequestError) ? 'Requisição Ocorrida Com Erro' : 'Requisição Ocorrida com Sucesso';
                                const styles = `padding: ${spacing}; background-color: ${BG}; color: white;`;

                                if (!data) {
                                    data = '[SEM DADOS] ' + ResponseStatus;
                                }
                                console.log(`%c${MSG}`, styles, data);
                            }

                            try {
                                let Type = Tipo;
                                if (Tipo === 'EMPTY') {
                                    data = {};
                                    Type = 'NOT AVAIL';
                                }
                                DoneCallBack(!RequestError, data, ControlTag, Response);
                            } catch (ex3) {
                                MainError = ex3;
                                throw ex3;
                            }


                        } catch (ex1) {
                            throw ex1;
                        }

                    }).catch((err) => {

                        if (!MainError) {
                            //if (Log) Log.Fatal(err);
                            DoneCallBack(false, err, ControlTag, Response);
                        } else {
                            // if (Log) Log.Fatal(MainError);
                            throw MainError;
                        }


                    });

            },
            ObterHeader: (TokenOrHeader) => {

                if (!TokenOrHeader) {
                    return {
                        "x-pnk-trackid": JSCore.Utils.GUID()
                    };
                }

                if (typeof TokenOrHeader === 'function') TokenOrHeader = TokenOrHeader();

                switch (Me.GetType(TokenOrHeader)) {
                    case 'String':
                        return {
                            'Authorization': `token ${TokenOrHeader}`,
                            "x-sd-trackid": JSCore.Utils.GUID()
                        };
                    case 'Object':
                        return TokenOrHeader;
                    default:
                        throw 'O parâmetro header de chamada de API do JSCore, deve ser um token (String) ou um objeto';
                }

            },
            GetType: (object) => {

                const stringConstructor = 'test'.constructor;
                const arrayConstructor = [].constructor;
                const objectConstructor = ({}).constructor;

                if (object === null) {
                    return 'null';
                }
                if (object === undefined) {
                    return 'undefined';
                }
                if (object.constructor === stringConstructor) {
                    return 'String';
                }
                if (object.constructor === arrayConstructor) {
                    return 'Array';
                }
                if (object.constructor === objectConstructor) {
                    return 'Object';
                }
                {
                    return 'desconhecido';
                }
            },
            ObterBody: (Params, UseFormData, ModoSend) => {

                if (!Params) {
                    return null;
                }

                if (UseFormData || ModoSend === 'multipart/form-data') {
                    if (!(Params instanceof FormData)) {
                        if (ModoSend === 'multipart/form-data') {
                            return Me.JsonToFormData(Params);
                        } else {
                            return Me.EncodeURLFormData(Me.JsonToFormData(Params));
                        }
                    } else {
                        return Params;
                    }
                } else {

                    if (typeof Params === 'object') {
                        return JSON.stringify(Params);
                    } else {
                        return Params.toString();
                    }

                }

            },
            EncodeURLFormData: (FormData) => {

                let StrRet = '';

                function Encode(Str) {
                    return encodeURIComponent(Str).replace(/%20/g, '+');
                }

                for (var KeyVal of FormData.entries()) {
                    if (typeof KeyVal[1] == 'string') {
                        StrRet += ((StrRet.length > 0) ? '&' : '') + Encode(KeyVal[0]) + '=' + Encode(KeyVal[1]);
                    }
                }
                return StrRet;
            },
            JsonToFormData: (Params) => {

                function isJsonObject(val) {
                    return !isArray(val) && typeof val === 'object' && !!val && !(val instanceof Blob) && !(val instanceof Date);
                }

                function isArray(val) {
                    return {}.toString.call(val) === '[object Array]';
                }


                function ConversaoRecursiva(jsonObject, parentKey, FormDataAcumulado) {

                    const FData = FormDataAcumulado || new FormData();

                    let Index = 0;

                    for (let key in jsonObject) {

                        if (!jsonObject.hasOwnProperty(key)) {
                            Index++;
                            continue;
                        }

                        let propName = parentKey || key;
                        const propValue = jsonObject[key];


                        if (parentKey && isJsonObject(jsonObject)) {
                            propName = parentKey + '[' + key + ']';
                        }

                        if (parentKey && isArray(jsonObject)) {
                            if (isArray(propValue)) {
                                propName = parentKey + '[' + Index + ']';
                            } else {
                                //Importante: Revisar se necessário
                                //propName = parentKey + '[]';
                                propName = parentKey;
                            }
                        }

                        if (isArray(propValue) || isJsonObject(propValue)) {

                            ConversaoRecursiva(propValue, propName, FData);

                        } else if (propValue instanceof FileList) {
                            for (let j = 0; j < propValue.length; j++) {
                                FData.append(propName + '[' + j + ']', propValue.item(j));
                            }
                        } else if (propValue instanceof Blob) {
                            FData.append(propName, propValue, propValue.name);
                        } else if (propValue instanceof Date) {
                            FData.append(propName, propValue.toISOString());
                        } else if (propValue !== null && propValue !== undefined) {
                            FData.append(propName, propValue);
                        }

                        Index++;
                    }
                    return FData;
                }

                return ConversaoRecursiva(Params);


            }
        };

        const APIRet = {
            MapEndPoint: Me.MontarEndpoint,
            Get: (url, tokenOrHeader, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, null, startCallback, doneCallBack, null, 'GET', false);
            },
            PostForm: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/x-www-form-urlencoded', 'POST', true);
            },
            PostJson: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/json', 'POST', false);
            },
            PostBytes: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'multipart/form-data', 'POST', true);
            },
            PutForm: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/x-www-form-urlencoded', 'PUT', true);
            },
            PutJson: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/json', 'PUT', false);
            },
            PutBytes: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'multipart/form-data', 'PUT', true);
            },
            PatchForm: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/x-www-form-urlencoded', 'PATCH', true);
            },
            PatchJson: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/json', 'PATCH', false);
            },
            PatchBytes: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'multipart/form-data', 'PATCH', true);
            },
            Delete: (url, tokenOrHeader, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, null, startCallback, doneCallBack, null, 'DELETE', false);
            },
            TryGetError: (Dados, Default = null) => {


                if (!Default) {
                    Default = 'Ocorreu um erro inesperado';
                }
                if (!Dados) {
                    return Default;
                }

                if (!Dados.hasOwnProperty('proto') || Dados.proto !== 'PNKProto') {
                    return Default;
                }

                if (Dados.hasOwnProperty('uIMensagem')) return Dados.uIMensagem;
                if (Dados.hasOwnProperty('title')) return Dados.title;

                return Default;

            },
            ShowErro: (Dados, Default = null, Title = 'Erro Ocorrido') => {

                if (Utils.CheckMobile() && Title === 'Erro Ocorrido') { Title = null }
                // ReSharper disable once VariableUsedInInnerScopeBeforeDeclared
                Popup.Toast.Erro(APIRet.TryGetError(Dados, Default), Title);
            },
            StoreToken(Token, Validade) {

                let Cookie = `${encodeURIComponent(window.appConfigs.ckn)}=${encodeURIComponent(Token)}; path=/`;
                if (Validade instanceof Date) { Cookie += `; expires=${Validade.toUTCString()}`; }
                document.cookie = Cookie;

            }

        };

        Object.defineProperties(APIRet,
            {
                'Token': {
                    get: () => {

                        const Cookies = document.cookie.split(';');

                        for (let Cookie of Cookies) {
                            const [K, V] = Cookie.trim().split('=');
                            if (K === window.appConfigs.ckn) {
                                return decodeURIComponent(V);
                            }
                        }

                        return null;
                    }
                },
                'APIHost': {
                    get: () => {
                        return window.appConfigs.apiUrl;
                    }
                }
            });

        return APIRet;
    })();
    //=========================================================
    //  Popups
    //=========================================================
    const Popup = (() => {

        let _Confirm;

        function ToastControl() {

            if (!window.iziToast) {
                if (InDebugMode) {
                    console.warn('O componente IziToast Toast não está disponível.');
                    return;
                }
            }

            function ObterToastConfigs(Configs, Mensagem, Titulo, BgColor, IconColor, Icon, CssClass, MessageColor, TitleColor) {

                const Cfgs = Configs || {};

                if (Cfgs.timeOut !== null && Cfgs.timeOut !== undefined) {
                    Cfgs.timeout = Cfgs.timeOut;
                }

                if (Cfgs.timeout === null || Cfgs.timeout === undefined) {
                    Cfgs.timeout = 5000;
                }

                const Ret = {
                    timeout: Cfgs.timeout,
                    transitionOut: Cfgs.transitionOut || 'slide',
                    layout: Cfgs.layout || 2,
                    animateInside: Cfgs.animateInside || false,
                    position: Cfgs.position || 'bottomCenter',
                    title: Titulo || '<span class="d-none"></span>',
                    backgroundColor: Cfgs.backgroundColor || BgColor,
                    iconColor: Cfgs.iconColor || IconColor,
                    icon: Cfgs.icon || Icon,
                    class: Cfgs.class || CssClass,
                    message: Mensagem
                };

                if (MessageColor) {
                    Ret.messageColor = MessageColor;
                }

                if (TitleColor) {
                    Ret.titleColor = TitleColor;
                }


                return Ret;
            }

            const ToastCnt = {
                Erro: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || '', '#ffa3a3', '#ff0000', 'fa-regular fa-circle-xmark', 'izitoast-erro'));
                },
                Sucesso: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || '', '#339437', '#b8ff66', 'fa-light fa-circle-check', 'izitoast-erro', 'white', 'white'));
                },
                Info: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || '', '#2196f3', 'white', 'fa-light fa-circle-info', 'izitoast-info', 'white', 'white'));
                },
                Alerta: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || '', '#ffe7c5', 'orange', 'fa-light fa-triangle-exclamation', 'izitoast-alerta'));
                },
                Show: (Configs) => {
                    window.iziToast.show(Configs);
                }
            };

            return ToastCnt;

        }
        function ConfirmControl() {
            throw new Erro('Obsoleto');
        }
        function Modal() {

            const Me = {
                Show: (Seletor, Volatil, CriadoCallBack, ShowCallBack, FechandoCallBack, FechadoCallBack) => {


                    const $El = $(Seletor);
                    if ($El.length === 0) {
                        console.warn('Seletor de modal inexistente', Seletor);
                        return null;
                    }
                    if ($El.length > 1) {
                        console.warn('O seletor de modal aponta para mais de um elemento', Seletor);
                        return null;
                    }

                    const El = $El[0];

                    El.ModalEvents = {
                        OnShowing: (e) => { Me.CallBackInvoke(CriadoCallBack, e); },
                        OnShow: (e) => { Me.CallBackInvoke(ShowCallBack, e); },
                        OnHidding: (e) => { Me.CallBackInvoke(FechandoCallBack, e); },
                        OnHide: () => { Me.CallBackInvoke(FechadoCallBack, { type: 'hidden.bs.modal', currentTarget: El }); }
                    }

                    El.addEventListener('show.bs.modal', El.ModalEvents.OnShowing);
                    El.addEventListener('shown.bs.modal', El.ModalEvents.OnShow);
                    El.addEventListener('hide.bs.modal', El.ModalEvents.OnHidding);
                    El.addEventListener('hidden.bs.modal', El.ModalEvents.OnHide);


                    const Ret = new bootstrap.Modal(El,
                        {
                            keyboard: Volatil
                        });

                    Ret.Eventos = {
                        CriadoCallBack: CriadoCallBack,
                        ShowCallBack: ShowCallBack,
                        FechandoCallBack: FechandoCallBack,
                        FechadoCallBack: FechadoCallBack
                    };

                    Ret.show();


                    El.Modal = {
                        Element: El,
                        Eventos: Ret.Eventos,
                        Close: () => {


                            const Evts = El.ModalEvents;

                            El.removeEventListener('show.bs.modal', Evts.OnShowing);
                            El.removeEventListener('shown.bs.modal', Evts.OnShow);
                            El.removeEventListener('hide.bs.modal', Evts.OnHidding);
                            El.removeEventListener('hidden.bs.modal', Evts.OnHide);


                            delete El.Modal;
                            delete El.ModalEvents;

                            const Inst = bootstrap.Modal.getInstance(El);
                            Inst.hide();
                            setTimeout(() => { Inst?.dispose(); }, 500);

                        }
                    };

                    return El.Modal;

                },
                CallBackInvoke: function (CallBack, Params) {

                    if (Params.type === 'hide.bs.modal') {
                        //Evita Erros Aria-hidden
                        if (document.activeElement) document.activeElement.blur();
                    }


                    if (Params.type === 'hidden.bs.modal') {

                        try {
                            if (!!CallBack && typeof CallBack === 'function') CallBack(Params);
                        } catch (e) {
                            Log.error(e);
                        }

                        if (Params.currentTarget.Modal) Params.currentTarget.Modal.Close();
                        return;
                    }

                    if (!CallBack) return;

                    if (typeof CallBack === 'function') CallBack(Params);
                },
                GetInstance: (Seletor) => {

                    function SetProp(EventoObj, CallBackFieldKey, BSEvento, CallBackValue, Element) {

                        if (CallBackValue) {

                            if (EventoObj[CallBackFieldKey]) {
                                Element.removeEventListener(BSEvento, EventoObj[CallBackFieldKey]);
                            }
                            EventoObj[CallBackFieldKey] = (e) => { Me.CallBackInvoke(CallBackValue, e); };
                            Element.addEventListener(BSEvento, EventoObj[CallBackFieldKey]);

                        } else {
                            if (EventoObj[CallBackFieldKey]) {
                                Element.removeEventListener(BSEvento, EventoObj[CallBackFieldKey]);
                                EventoObj[CallBackFieldKey] = null;
                            }
                        }

                    }

                    const $El = $(Seletor);
                    if ($El.length === 0) {
                        console.warn("Seletor de modal inexistente", Seletor);
                        return null;
                    }

                    const Inst = bootstrap.Modal.getInstance($El[0]);
                    if (!Inst) {
                        console.warn("Instância de modal não encontrada", Seletor);
                        return Inst;
                    }

                    if (!Inst.Modal) {
                        const El = $El[0];

                        const Eventos = {};

                        Object.defineProperties(Eventos,
                            {
                                CriandoCallBack: {
                                    get: () => {
                                        return Eventos._CriandoCallBack;
                                    },
                                    set: (value) => {
                                        SetProp(Eventos, '_CriandoCallBack', 'show.bs.modal', value, El);
                                    }
                                },
                                ShowCallBack: {
                                    get: () => {
                                        return Eventos._ShowCallBack;
                                    },
                                    set: (value) => {
                                        SetProp(Eventos, '_ShowCallBack', 'shown.bs.modal', value, El);
                                    }
                                },
                                FechandoCallBack: {
                                    get: () => {
                                        return Eventos._FechandoCallBack;
                                    },
                                    set: (value) => {
                                        SetProp(Eventos, '_FechandoCallBack', 'hide.bs.modal', value, El);
                                    }
                                },
                                FechadoCallBack: {
                                    get: () => {
                                        return Eventos._FechadoCallBack;
                                    },
                                    set: (value) => {
                                        SetProp(Eventos, '_FechadoCallBack', 'hidden.bs.modal', value, El);
                                    }
                                }

                            }
                        );


                        Inst.Modal = {
                            Element: El,
                            Close: () => {
                                delete El.Modal;
                                const Inst = bootstrap.Modal.getInstance(El);
                                Inst.hide();
                                setTimeout(() => { Inst.dispose(); }, 500);
                            },
                            Eventos: Eventos
                        };
                    }

                    return Inst.Modal;
                },
                CaptureClose: (CallBackModalClose) => {
                    $('.js-modal-close').on('click', (e) => {
                        Me.OnCloseModal(e, CallBackModalClose);
                    });
                },
                AutoFocusOnOpen: () => {

                    $('modal-win').on('shown.bs.modal',
                        function () {
                            $(this).find('[autofocus]').focus();
                        });

                }
            };

            return {
                Show: Me.Show,
                ObterModal: Me.GetInstance,
                AutoFocusOnOpen: Me.AutoFocusOnOpen
            };

        };
        function AlertControl(Mensagem, Titulo, CloseCallBack, RetData, Configs) {


            if (!Mensagem) Mensagem = 'null';
            if (Mensagem.length === 0) Mensagem = '(Sem mensagem)';

            const Defaults = {

                ehAlert: true,
                alertButtonCaption: 'Ok',
                alertTituloIconClass: 'fa-light fa-circle-info',
                confirmTituleIconClass: 'fa-light fa-triangle-exclamation',
                confirmDangerButton: 2,
                confirmButton1Text: 'Sim',
                confirmButton2Text: 'Não',
                confirmBtnDangerClass: 'pnk-alert-btn-dng',
                confirmBtnSafeClass: 'pnk-alert-btn-safe'

            }

            const Opts = {};
            $.extend(Opts, Defaults, Configs);

            const Template = `
                <div class="js-pnk-alert pnk-alert-overlay fade-enter">
                    <div class="pnk-alert-container">
                        <span class="pnk-alert-text-grid">
                            <h4 class="pnk-alert-title js-pnk-alert-titulo"></h4>
                            <p class="pnk-alert-text js-pnk-alert-mensagem"></p>
                        </span>
                        <div class="pnk-alert-btn-grid js-pnk-alert-btns">
                            <button class="pnk-alert-btn pnk-alert-btn-1 js-btn js-btn-1" data-btn='1'><span></span></button>
                            <button class="pnk-alert-btn pnk-alert-btn-2 js-btn js-btn-2" data-btn='2'><span></span></button>
                        </div>
                    </div>
                </div>
            `;

            const $Template = $(Template);

            $('.js-pnk-alert-mensagem', $Template).html(Mensagem);
            if (!Titulo || typeof Titulo !== 'string' || Titulo.length === 0) {
                $('.js-pnk-alert-titulo', $Template).remove();
            } else {

                const IconClass = Opts.ehAlert ? Opts.alertTituleIconClass : Opts.confirmTituleIconClass;

                if (IconClass) {
                    const TSpan = document.createElement('span');
                    TSpan.innerText = Titulo;

                    $('.js-pnk-alert-titulo', $Template).html(`<i class="me-2 ${IconClass}"></i>`).append(TSpan);
                } else {
                    $('.js-pnk-alert-titulo', $Template).text(Titulo);
                }
            }

            if (Opts.ehAlert) {
                $('.js-pnk-alert-btns', $Template).addClass('pnk-alert-alert');
                $('.js-btn-2', $Template).remove();
                $('.js-btn-1', $Template).text(Opts.alertButtonCaption).on('click', (e) => {

                    const $Alert = $(e.currentTarget).closest('.js-pnk-alert');
                    $Alert.addClass('pnka-fade-leave-to');

                    setTimeout(() => {

                        $Alert.remove();

                        if (CloseCallBack && typeof CloseCallBack === 'function') {
                            $Alert.remove();
                            CloseCallBack(RetData);
                        }

                    }, 300);


                });

            } else {

                if (!(CloseCallBack && typeof CloseCallBack === 'function')) throw ('A chamada de alert de confirmação deve ter um callback de retorno');

                const Btn1Class = (Opts.confirmDangerButton === 1) ? Opts.confirmBtnDangerClass : Opts.confirmBtnSafeClass;
                const Btn2Class = (Opts.confirmDangerButton === 1) ? Opts.confirmBtnSafeClass : Opts.confirmBtnDangerClass;
                $('.js-btn-1', $Template).addClass(Btn1Class).children().text(Opts.confirmButton1Text);
                $('.js-btn-2', $Template).addClass(Btn2Class).children().text(Opts.confirmButton2Text);

                $('.js-btn', $Template).on('click', (e) => {

                    const $Alert = $(e.currentTarget).closest('.js-pnk-alert');
                    $Alert.addClass('pnka-fade-leave-to');

                    setTimeout(() => {

                        $Alert.remove();
                        CloseCallBack(e.currentTarget.dataset.btn === '1', RetData);

                    }, 300);
                });
            }

            $('body').append($Template).addClass('pnka-fade-enter-active');

        }

        const Retorno = {
            Confirm: (Mensagem, ResultCallBack, Titulo, RetData = null, DangerBtn = 2, Configs = null) => {

                Configs = Configs || {
                    confirmDangerButton: DangerBtn
                };
                Configs.ehAlert = false;

                AlertControl(Mensagem, Titulo, ResultCallBack, RetData, Configs);
            },
            ConfirmAsync: (Mensagem, Titulo, RetData = null, DangerBtn = 2, Configs = null) => {

                Configs = Configs || {
                    confirmDangerButton: DangerBtn
                };
                Configs.ehAlert = false;

                return new Promise((Resolve) => {
                    AlertControl(Mensagem, Titulo, (Confirmado, ExData) => {
                        Resolve({ Confirmado, ExData });
                    }, RetData, Configs);
                });


            },
            Alert: (Mensagem, Titulo, CloseCallBack = null, RetData = null, Configs = null) => {

                Configs = Configs || {};
                Configs.ehAlert = true;

                AlertControl(Mensagem, Titulo, CloseCallBack, RetData, Configs);
            },
            AlertAsync: (Mensagem, Titulo, RetData, Configs = null) => {

                Configs = Configs || {};
                Configs.ehAlert = true;

                return new Promise((Resolve) => {
                    AlertControl(Mensagem, Titulo, (ExData) => {
                        Resolve(ExData);
                    }, RetData, Configs);
                });

            }
        };

        Retorno.Confirmar = Retorno.Confirm;

        Object.defineProperties(Retorno,
            {
                'Toast': {
                    get: () => {
                        return ToastControl();
                    }
                },
                'Modal': {
                    get: () => {
                        return new Modal();
                    }
                }

            });

        return Retorno;
    })();
    //=========================================================
    //  Utils
    //=========================================================
    const Utils = (() => {

        const UtilsInner = {
            NotImplemented: () => {
                JSCore.Popup.Toast.Erro('Este recurso está em desenvolvimento e ainda não está disponível nesta versão.', 'Em Desenvolvimento');
                throw new Error('Não implementado');
            },
            GUID: () => {
                return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g,
                    function (c) {
                        const r = Math.random() * 16 | 0, v = c === 'x' ? r : (r & 0x3 | 0x8);
                        return v.toString(16);
                    });
            },
            LaddaBind: (Selector = null) => {

                const CLASS_LADDA_SELECTOR = '.js-spin-button';

                let elems;
                if (!Selector) {
                    elems = Array.prototype.slice.call(document.querySelectorAll(CLASS_LADDA_SELECTOR));
                } else {
                    const $El = $(Selector);
                    //Verifica se o seletor é um container  
                    if ($El.length === 1 && !$El.hasClass(CLASS_LADDA_SELECTOR)) {
                        elems = $(CLASS_LADDA_SELECTOR, $El).get();
                    } else {
                        elems = $(Selector).get();
                    }
                }

                let LaddaObj;

                try {
                    LaddaObj = Ladda || window.Ladda;
                } catch (e) {
                    console.warn("O pluggin Ladda não está disponível");
                    return;
                }

                elems.forEach(function (el) {
                    if (!el.spin) {
                        LaddaObj.bind(el);
                    }
                });
            },
            LaddaStop: (obj) => {


                if (!obj) return;

                const f = JSCore.Utils.LaddaStop;

                if (typeof (obj) == 'string') {
                    const $el = $(obj);
                    if ($el.length > 0);
                    f($el.get());
                    return;
                }

                if (Array.isArray(obj)) {
                    obj.forEach((p1, p2) => {
                        (typeof (p1) === 'number') ? f(p2) : f(p1);
                    });
                    return;
                }

                if (obj.hasOwnProperty('currentTarget')) {
                    f(obj.currentTarget);
                    return;
                }
                if (obj.hasOwnProperty('target')) {
                    f(obj.target);
                    return;
                }

                if (obj.spin) {
                    setTimeout(() => {
                        obj.spin.stop();
                    }, 50);
                }
            },
            Lock: (Seletor, Mensagem = 'Carregando...', Horizontal = false, IconSz = null, options = null) => {


                function Instance(SeletorInterno, MensagemInterna, EhHorizontal, sz, options) {

                    options = options || {};

                    let _CallBack = null;
                    const _SeletorInterno = SeletorInterno;

                    const Ret = {

                        Lock: () => {

                            $(SeletorInterno).waitMe({
                                effect: options.effect ? options.effect : 'timer',
                                text: MensagemInterna,
                                bg: options.bg ? options.bg : 'rgba(255, 255, 255, 0.5)',
                                color: options.color ? options.color : '#999',
                                maxSize: (sz) ? sz : '',
                                waitTime: -1,
                                textPos: (EhHorizontal) ? 'horizontal' : 'vertical',
                                fontSize: options.fontSize ? options.fontSize : '',
                                source: '',
                                onClose: function (el) {
                                    if (_CallBack && typeof (_CallBack) === 'function') {
                                        _CallBack(el);
                                    }
                                }
                            });

                        },

                        Unlock: () => {
                            $(_SeletorInterno).waitMe('hide');
                        }

                    };

                    Ret.Lock();

                    const ObjRet = {
                        UnLock: Ret.Unlock
                    };

                    Object.defineProperty(
                        ObjRet,
                        'OnClose',
                        {
                            get: () => _CallBack,
                            set: (value) => _CallBack = value
                        });

                    return ObjRet;
                }


                return new Instance(Seletor, Mensagem, Horizontal, IconSz, options);
            },
            ToNum: (value) => {

                if (!value) return null;

                value = value.toString().replace(/[^0-9,-]+/gi, '');
                value = value.replaceAll(',', '.');

                return isNaN(value) ? null : parseFloat(value);
            },
            ScrollTo(Selector, OffSetY = 16) {

                const $El = $(Selector);
                const El = $El[0];
                if ($El.length === 0) {
                    console.warn('Solicitado o scroll para um elemento inexistente', Selector);
                }

                const Wrap = document.querySelector('.content-inner');


                if (OffSetY > 0) {
                    const navBarHeighth = $('.js-navbar-main')[0].getBoundingClientRect().height;


                    const ScrollFunc = function (event) {
                        const Cords = El.getBoundingClientRect();
                        if (navBarHeighth === Math.round(Cords.top)) {
                            Wrap.removeEventListener('scroll', ScrollFunc);
                            Wrap.scrollBy(0, -1 * OffSetY);
                        }

                    };

                    Wrap.addEventListener('scroll', ScrollFunc);
                }

                $El[0].scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });

            },
            ToIntOu(Valor, Default) {

                if (!Valor) {
                    return Default;
                }

                if (typeof Valor == 'number') {
                    return Valor;
                }

                if (typeof Valor !== 'string') {
                    return Default;
                }

                if (Valor.length === 0) {
                    return Default;
                }

                return isNaN(Valor) ? Default : parseInt(Valor);

            },
            ToDate(Data, IncluirTime = true, IncluirSegundos = false) {

                const Opts = {
                    day: '2-digit',
                    month: '2-digit',
                    year: 'numeric',
                };

                if (IncluirTime) {
                    Opts.hour = '2-digit';
                    Opts.minute = '2-digit';

                    if (IncluirSegundos) {
                        Opts.second = '2-digit';
                    }
                }


                return new Intl.DateTimeFormat('pt-BR', Opts).format(new Date(Data)).replaceAll(',', '');

            },
            MonitorarEnterEscape: (Selector, EnterCallBack, EscapeCallBack) => {

                $(Selector).on('keyup', (e) => {

                    let CB;

                    if (e.keyCode === 13 || e.which === 13) {
                        CB = EnterCallBack;
                    } else if (e.keyCode === 27 || e.which === 27) {
                        CB = EscapeCallBack;
                    }

                    if (CB) {
                        try {
                            if (typeof (CB) === 'function') {
                                CB(e);
                            } else {
                                console.warning('O callback deve ser uma função');
                            }

                        } catch (e) {
                            throw e;
                        }
                    }

                });

            },
            ObterQueryString: () => {

                let Query = window.location.search.slice(1);

                const Obj = {};

                if (Query) {

                    Query = Query.split('#')[0];

                    const Arr = Query.split('&');

                    for (let i = 0; i < Arr.length; i++) {

                        const KeyVal = Arr[i].split('=');

                        // Em caso de: key[]=valor1&key[]=valor2
                        var ParamNum = undefined;
                        let ParamNome = KeyVal[0].replace(/\[\d*\]/, (Valor) => {
                            ParamNum = Valor.slice(1, -1);
                            return '';
                        });

                        let ParamValue = typeof (KeyVal[1]) === 'undefined' ? true : decodeURIComponent(KeyVal[1]);

                        ParamNome = ParamNome.toLowerCase();

                        //Se o parametro ja existir, converte em array
                        if (Obj[ParamNome]) {
                            // converter valor para array (se ainda for string)
                            if (typeof Obj[ParamNome] === 'string') {
                                Obj[ParamNome] = [Obj[ParamNome]];
                            }
                            // Se nenhum index de array for especificado
                            // Coloca o valor no fim da array
                            if (typeof ParamNum === 'undefined') {
                                Obj[ParamNome].push(ParamValue);
                            } else {
                                Obj[ParamNome][ParamNum] = ParamValue;
                            }
                        } else {
                            Obj[ParamNome] = ParamValue;
                        }
                    }
                }

                return Obj;
            },
            CheckAPIErro: (ErroCode, Dados) => {

                if (!Dados) return false;
                if (!Dados.hasOwnProperty('proto')) return false;
                if (Dados.success) return false;
                if (Dados.payload) Dados = Dados.payload;
                return (Dados.codigo === ErroCode || Dados.errorCode === ErroCode);
            },
            CheckMobile: () => {

                const Match = (navigator.userAgent.match(/Android/i)
                    || navigator.userAgent.match(/webOS/i)
                    || navigator.userAgent.match(/iPhone/i)
                    || navigator.userAgent.match(/iPad/i)
                    || navigator.userAgent.match(/iPod/i)
                    || navigator.userAgent.match(/BlackBerry/i)
                    || navigator.userAgent.match(/Windows Phone/i));

                return (!!Match && Match.length >= 1);

            },
            TrocarTemplate(TemplateSelector, ContainerSelector, PosTrocaCallBack) {

                $(ContainerSelector).html('').append($(TemplateSelector)[0].content.cloneNode(true));
                if (PosTrocaCallBack && typeof PosTrocaCallBack === 'function') PosTrocaCallBack();

            },
            HumanizarNumero: (Numero, Digitos = 2, IncluirPlus = true) => {

                if (Numero < 1000) return Numero;

                const Item = _NumRanges.findLast(X => Numero >= X.Divisor);
                let Ret = Item ? (Numero / Item.Divisor).toFixed(Digitos) : '0';

                if (Ret.includes('.')) {
                    Ret = Ret.replace(/\.?0+$/, '');
                }

                Ret += Item ? Item.Sufixo : '';

                if (!IncluirPlus) return Ret;
                const RequerPlus = (Numero % Item.Divisor) !== 0;

                const Plus = RequerPlus ? '+' : '';
                return Plus + Ret;
            },
            Normalizar: (Str) => {
                return Str.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase();
            }
        };

        return UtilsInner;

    })();
    //=========================================================
    //  Bind
    //=========================================================
    const Bind = (() => {

        const EhCheckbox = el => el.type === 'checkbox';
        const EhRadio = el => el.type === 'radio';
        const EhSelect = el => el.nodeName.toLowerCase() === 'select';
        const EhInputField = el => el.nodeName.toLowerCase() === 'input-field';
        const EhInput = el => 'value' in el;
        const ToSet = v => new Set(Array.isArray(v) ? v : [v]);

        const Me = {
            BindAll: (ModelName, Model, Container = document) => {

                if (!ModelName || ModelName.length === 0) {
                    throw new Error('O parâmetro Model deve conter um nome para o objeto model');
                }

                if (!Model) {
                    throw new Error('O parâmetro Model deve conter um objeto Model ou um array de objetos model');
                }

                const $Elementos = $('[data-bind]', Container);
                $Elementos.get().forEach((o) => {

                    const ModelStr = o.dataset.bind;
                    const Splited = ModelStr.split('.');

                    if (Splited.length < 2) {
                        console.warn(
                            `O bind do elemento '${o.id}' não contem uma definição válida Model.Property valor atual: '${ModelStr}'`);
                    } else if (Splited.length > 2) {

                        Model[Splited[1]] = Model[Splited[1]] || {}

                        if (Splited[0] === ModelName) {
                            Me.Bind(o, Model[Splited[1]], Splited[2]);
                        }

                    } else {

                        if (Splited[0] === ModelName) {
                            Me.Bind(o, Model, Splited[1]);
                        }
                    }

                });

                return Model;
            },
            Bind: (Seletor, Obj, Prop, Attr, Getter, Setter, OnChangeCallBack) => {

                Obj = Obj || {};
                if (typeof Prop !== 'string' || Prop.length === 0) {
                    throw new Error(`O argumento 'prop' deve ser uma string com o nome da propriedade a ser bindada.`);
                }

                Obj.Assign = (Source, MapCallBack) => { Me.Assign(Source, Obj, MapCallBack); };

                Me.CheckValorInicial(Obj, Prop);
                const ObjetoNaoBindado = {};

                if (!Getter) {
                    Getter = () => Me.GetValue(Prop, Seletor, Attr, ObjetoNaoBindado);
                }

                if (!Setter) {
                    Setter = (value) => Me.SetValue(Prop, value, Seletor, Attr, ObjetoNaoBindado);
                }

                return Me.BindProp({ Obj, Prop, Getter, Setter, OnChangeCallBack });
            },
            BindProp: ({ Obj, Prop, Getter, Setter, OnChange }) => {
                Obj.ToModel = () => {
                    return JSON.parse(JSON.stringify(Obj));
                };
                const descriptor = {
                    get: () => Getter(),
                    set: value => {
                        if (OnChange) {
                            const oldValue = Getter(Prop);
                            if (oldValue !== value) {
                                OnChange(oldValue, value);
                            }
                        }
                        Setter(value);
                    },
                    configurable: true,
                    enumerable: true
                };
                Object.defineProperty(Obj, Prop, descriptor);
                return Obj;
            },
            CheckValorInicial: (Obj, Prop) => {
                const ValorAntigo = Obj[Prop];
                if (ValorAntigo !== undefined) {
                    console.info(`Property '${Prop}' já existe no objeto. A definição anterior será substituida, mas manterá o valor antigo de ${ValorAntigo}.`);
                    Obj[Prop] = ValorAntigo;
                }

                return ValorAntigo;
            },
            GetValue: (Prop, Seletor, Attr, ObjNaoBindado) => {
                if (Seletor) return Me.GetDomVal(Seletor, Attr);
                return ObjNaoBindado[Prop];
            },
            SetValue: (Prop, Value, Seletor, Attr, ObjNaoBindado) => {
                if (Seletor) {
                    Me.SetDomVal(Seletor, Value, Attr);
                    return;
                }
                ObjNaoBindado[Prop] = Value;
            },
            GetDomVal: (Seletor, Attr) => {

                const $Elementos = $(Seletor);

                if ($Elementos.length === 0) {
                    console.warn(`Não foram encontrados elementos para bindar com o seletor '${Seletor}'`);
                    return null;
                }

                let El = $Elementos[0];
                if (Attr) return El.getAttribute(Attr);

                if (!EhInput(El)) return El.innerHTML;

                if (EhCheckbox(El)) {
                    return $Elementos.get().filter(e => EhCheckbox(e) && e.checked).map(e => e.checked)[0];
                }

                if (EhSelect(El)) {
                    const Opts = [...El.querySelectorAll('option')];
                    const Opt = Opts.filter(op => op.selected).map(op => op.value);

                    if (Opt.length < 2) {
                        return (Opt.length === 1) ? Opt[0] : null;
                    }

                    return Opt;
                }

                if (EhRadio(El)) {
                    El = $Elementos.get().filter(EhRadio).find(e => e.checked);
                    if (!El) return undefined;
                }

                if (EhInputField(El)) {
                    return El.getAttribute('value');
                }

                return El.value;
            },
            SetDomVal: (Seletor, Value, Attr) => {
                const $Elementos = $(Seletor);
                if ($Elementos.length === 0) return;

                const El = $Elementos[0];
                if (EhCheckbox(El)) {
                    const v = ToSet(Value);
                    $Elementos.get().filter(EhCheckbox).forEach(e => e.checked = v.has(e.value) || v.has(e.name));
                    return;
                }

                if (EhSelect(El)) {
                    const v = ToSet(Value);
                    El.querySelectorAll('option').forEach(op => op.selected = v.has(op.value));
                    return;
                }

                if (EhRadio(El)) {
                    $Elementos.get().filter(EhRadio).forEach(e => e.checked = e.value === Value);
                    return;
                }

                $Elementos.get().forEach(el => Me.SetElementValue(el, Value, Attr));
            },
            SetElementValue: (Elemento, Value, Attr) => {
                if (Attr) {
                    Elemento.setAttribute(Attr, Value);
                } else if (EhInput(Elemento)) {
                    Elemento.value = Value;
                } else if (EhInputField(Elemento)) {
                    Elemento.setAttribute('value', Value);
                } else {
                    Elemento.innerHTML = Value;
                }
            },
            Assign: (source, target, MapCallBack) => {


                if (MapCallBack && typeof MapCallBack !== 'function') {
                    throw new Error(`O MapCallBack deve ser uma função de callback.`);
                }

                const HasCallBack = typeof MapCallBack === 'function';

                for (const key in source) {
                    if (source.hasOwnProperty(key) && target.hasOwnProperty(key)) {

                        if (HasCallBack) {
                            target[key] = MapCallBack(source, target, key, source[key]);
                        } else {
                            if (typeof (source[key]) === 'object') {
                                if (target[key].Assign) {
                                    target[key].Assign(source[key]);
                                }
                            } else {
                                target[key] = source[key];
                            }

                        }

                    }
                }

            }
        }


        return {
            Bind: Me.Bind,
            BindAll: Me.BindAll
        };

    })();
    //=========================================================
    //  Combos
    //=========================================================
    const Combos = (() => {

        const ComboRet = {
            Sort: (selector) => {

                let options = $('option', $(selector));

                if (options.length === 0) {
                    return;
                }

                if (options[0].dataset.nulloption) {
                    options = $(options).slice(1, options.length);
                }

                const arr = options.map(function (_, o) {
                    return {
                        t: $(o).text(),
                        v: o.value
                    };
                }).get();
                arr.sort(function (o1, o2) {
                    return o1.t > o2.t ? 1 : o1.t < o2.t ? -1 : 0;
                });
                options.each(function (i, o) {
                    o.value = arr[i].v;
                    $(o).text(arr[i].t);
                });

            },
            SelectID: (selector, value) => {

                $(selector).val(value);
                $(selector).get(0).dispatchEvent(new Event('change'));

            },
            IsSelecionado: (selector) => {

                const $optionSel = $('option:selected', $(selector));
                if ($optionSel.length === 0) {
                    return false;
                }

                if ($optionSel.attr('data-nulloption') === 'true') {
                    return false;
                }
                return !($optionSel.attr('value') === undefined || $optionSel.attr('value') === null);

            },
            ObterOptionsPeloValor: (selector, value) => {

                const options = $('option', $(selector));

                if (options.length === 0) {
                    return undefined;
                }

                const ret = [];

                options.each(function (i, o) {
                    if (o.getAttribute('value') === value.toString()) {
                        ret.push(o);
                    }
                });

                if (ret.length === 1) {
                    return ret[0];
                } else if (ret.length === 0) {
                    return undefined;
                } else {
                    return ret;
                }

            },
            ObterOptionSelecionado: (selector) => {

                const $optionSel = $('option:selected', $(selector));
                return $optionSel[0];
            },
            ObterSelecao: (selector) => {

                const $optionSel = $('option:selected', $(selector));

                return {
                    text: $optionSel.text(),
                    value: $optionSel.attr('value')
                };

            },
            ContemID: (selector, value) => {

                var options = $('option', $(selector));

                if (options.length === 0) {
                    throw 'O seletor não retornou nenhum select';
                }

                var ret = false;

                options.each(function (i, o) {
                    if (o.getAttribute('value') === value.toString()) {
                        ret = true;
                    }
                });

                return ret;
            },
            SelecionarPeloValue: (selector, value) => {

                $('option:selected', $(selector)).attr('selected', '');
                const opt = ComboRet.ObterOptionsPeloValor(selector, value);
                if (!opt) {
                    return;
                }

                let $opt = $(opt);

                if ($opt.length > 1) {
                    $opt = $($opt.get(0));
                }

                $opt.prop('selected', 'selected');

            },
            PreencherCombo(selector, dados, inserirSelecione = true) {

                var html = '';

                if (inserirSelecione) {
                    html = '<option data-nulloption="true">Selecione...</option>';
                }

                if (!dados || !({}.toString.call(dados) === '[object Array]')) {
                    $(selector).html(html);
                    return;
                }

                html += dados.map((o) => {

                    return `<option value="${o.value}">${o.text}</option>`;

                });

                $(selector).html(html);
            }
        };

        return ComboRet;

    })();

    //=========================================================
    //  Masks
    //=========================================================
    const Masks = (() => {

        const Me = {
            Moeda: (Selector) => {

                const Configs = {
                    mask: 'R$ num',  // habilita a mascara
                    overwrite: true,
                    autofix: false,
                    lazy: true,
                    blocks: {
                        num: {
                            mask: Number,
                            scale: 2,  // ´digitos após o separador decimal
                            signed: false,
                            thousandsSeparator: '.',
                            padFractionalZeros: true,  // se true, adiciona zeros fracionários
                            normalizeZeros: true,  // adiciona ou remove zeros do final
                            radix: ',',  // delimitados fracional
                            mapToRadix: [',']  // simbolos para processar fração
                        }
                    }
                };

                return Me.Mask(Selector, Configs);

            },
            Hora: (Selector) => {

                const Configs = {
                    overwrite: true,
                    autofix: true,
                    mask: "HH{:}mm",
                    lazy: true,
                    blocks: {
                        HH: {
                            mask: function (value) {
                                if (isNaN(value)) {
                                    return false;
                                }
                                const int_value = parseInt(value);
                                return value.length < 3 && 0 <= int_value && int_value <= 24;
                            },
                            maxLength: 2
                        },
                        mm: {
                            mask: IMask.MaskedRange,
                            placeholderChar: "0",
                            from: 0,
                            to: 59,
                            maxLength: 2
                        }
                    }
                };

                return Me.Mask(Selector, Configs);
            },
            Telefone: (Selector) => {

                const Configs = {
                    //overwrite: true,
                    autofix: true,
                    mask: [
                        {
                            mask: '(00) 0000-0000'
                        },
                        {
                            mask: '(00) 90000-0000'
                        }
                    ],
                    lazy: true,
                };

                return Me.Mask(Selector, Configs);
            },
            UDoc: (Selector) => {


                const Configs = {
                    autofix: true,
                    mask: [
                        {
                            mask: '000.000.000-00'
                        },
                        {
                            mask: '00.000.000/0000-00'
                        }
                    ],
                    lazy: true,
                };

                return Me.Mask(Selector, Configs);

            },
            Data: (Selector) => {

                const Configs = {
                    mask: Date,
                    pattern: 'd/`m/`Y',
                    blocks: {
                        d: {
                            mask: IMask.MaskedRange,
                            from: 1,
                            to: 31,
                            maxLength: 2,
                        },
                        m: {
                            mask: IMask.MaskedRange,
                            from: 1,
                            to: 12,
                            maxLength: 2,
                        },
                        Y: {
                            mask: IMask.MaskedRange,
                            from: 1900,
                            to: 9999,
                        },
                        format: date => {
                            let day = date.getDate();
                            let month = date.getMonth() + 1;
                            const year = date.getFullYear();

                            if (day < 10) day = `0${day}`;
                            if (month < 10) month = `0${month}`;

                            return [day, month, year].join('/');
                        },
                        parse: str => {
                            const DMY = str.split('/');
                            return new Date(DMY[2], DMY[1] - 1, DMY[0]);
                        },

                        autofix: true,
                        lazy: false,
                        overwrite: true
                    },
                    format: date => {
                        let day = date.getDate();
                        let month = date.getMonth() + 1;
                        const year = date.getFullYear();

                        if (day < 10) day = `0${day}`;
                        if (month < 10) month = `0${month}`;

                        return [year, month, day].join('-');
                    }

                };

                return Me.Mask(Selector, Configs);
            },
            Mask(Seletor, Configs) {

                const $El = $(Seletor);
                if ($El.length === 0) return null;

                if ($El.length > 1) {

                    const ret = [];

                    $El.each((_, o) => {
                        o.Mask = IMask(o, Configs);
                        ret.push(o.Mask);
                    });

                    return ret;
                }


                $El[0].Mask = IMask($El[0], Configs);
                return $El[0].Mask;
            },
            MaskAll(ContainerSel = document) {

                const $Elementos = $('[data-mask]', ContainerSel);
                $Elementos.each((i, o) => {

                    const DM = o.dataset.mask;
                    switch (DM.toLowerCase()) {
                        case 'moeda':
                            Me.Moeda($(o));
                            break;
                        case 'data':
                            Me.Data($(o));
                            break;
                        case 'hora':
                            Me.Hora($(o));
                            break;
                        case 'telefone':
                            Me.Telefone($(o));
                            break;
                        case 'udoc':
                            Me.UDoc($(o));
                            break;
                        default:
                            console.warn(`O objeto solicita um tipo de mascara não suportado pelo JSCore ${DM}`);
                    }

                });


            }
        };
        return Me;

    })();

    //=========================================================
    //  Log
    //=========================================================
    const Logs = (() => {


        function SentryLog(Titulo, Any, level) {


            if (typeof (Any) === 'object') {
                window.Sentry.addBreadcrumb({
                    category: 'debug',
                    message: 'Informação Capturada',
                    data: Any,
                    level: 'debug'
                });

                window.Sentry.withScope(function (scope) {
                    scope.clear();
                    scope.setLevel('info');

                    if (level === 'error') {
                        window.Sentry.captureException(new Error(`[${level.toUpperCase()}] ${(Titulo || 'Ocorrência')}`));
                    } else {
                        window.Sentry.captureMessage(`[${level.toUpperCase()}] ${(Titulo || 'Ocorrência')}`);
                    }

                });

            } else {

                window.Sentry.addBreadcrumb({
                    category: 'debug',
                    message: Any,
                    level: 'debug'
                });

                window.Sentry.withScope(function (scope) {
                    scope.setLevel(level);

                    if (level === 'error') {
                        window.Sentry.captureException(new Error(`[${level.toUpperCase()}] ${Titulo || Any}`));
                    } else {
                        window.Sentry.captureMessage(`[${level.toUpperCase()}] ${Titulo || Any}`);
                    }
                });

            }

        }

        return {
            Erro: (Any, Titulo = null) => {

                if (_IsDebugMode) {
                    console.error(Any, Titulo);
                    return;
                }
                SentryLog(Titulo, Any, 'error');

            },
            Warning: (Any, Titulo = null) => {

                if (_IsDebugMode) {
                    console.warn(Any, Titulo);
                    return;
                }
                SentryLog(Titulo, Any, 'warning');

            },
            Info: (Any, Titulo = null) => {

                if (_IsDebugMode) {
                    console.log(Any, Titulo);
                    return;
                }
                SentryLog(Titulo, Any, 'info');

            },
            RequestErro(Obj) {

                if (_IsDebugMode) return;
                window.Sentry.addBreadcrumb({
                    category: 'debug',
                    message: 'Dados de resposta da requisição',
                    data: Obj,
                    level: 'warning'
                });

                window.Sentry.withScope(function (scope) {
                    scope.setLevel('error');
                    window.Sentry.captureException(new Error('Request Erro'));
                });
            }
        };

    })();

    console.info('JSCore carregado corretamente.');

    Inicializacao.Pronto(() => {

        Utils.LaddaBind();
        if (Utils.CheckMobile()) {
            $('body').addClass('mobile');
        }
    });

    Inicializacao.Init();

    return {
        Pronto: Inicializacao.Pronto,
        API: API,
        Popup: Popup,
        IsDebugMode: InDebugMode(),
        GUID: Utils.GUID,
        Lock: Utils.Lock,
        Combos: Combos,
        Utils: Utils,
        Masks: Masks,
        Log: Logs,
        ToDate: Utils.ToDate,
        Bind: Bind.Bind,
        BindAll: Bind.BindAll,
        MaskAll: Masks.MaskAll,
        Pipeline: Pipeline,
        CheckAPIErro: Utils.CheckAPIErro
    };


})(window.$);