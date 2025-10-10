'use strict';
const EtapasControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.Pesquisas;
    const _Token = JSCore.API.Token;

    const _Priv = {
        CurrentEtapa: null,
        Etapas: [],
        EtapaData: []
    }

    const Me = {
        Init: () => {
            Me.BindEvents();
            Me.InitDragula();
        },
        BindEvents: () => {

            $('.js-add-etapa-mn-item').on('click', Me.OnAddMenuItemClick);
            $('#BtnSalvarControle').on('click', Me.SalvarControle);
            $('#BtnExcluirEtapa').on('click', Me.ExcluirEtapa);
            $('#BtnVisualizar').on('click', Me.IniciarVisualizacao);

            $('.view-btn').on('click', Me.OnPreviewModeClick);
        },
        InitDragula: () => {
            dragula([$('#EtapasContainer')[0]], {
                moves: function (el, source, handle, sibling) {
                    return true; // handle.classList.contains('handle');
                },
                direction: 'vertical',
                copy: false
            });
        },
        OnAddMenuItemClick: (e) => {

            e.preventDefault();

            const Action = e.currentTarget.dataset.tipo;
            if (Me.ChecarEhEtapaBloqueada()) {
                JSCore.Popup.Toast.Info('É preciso salvar a etapa atual antes de prosseguir.', 'Salvar etapa');
                return;
            }


            switch (Action) {
                case 'resposta-curta':
                    Me.AdicionarEtapa(new EtapaRespostaCurtaControl(JSCore, $, MTR));
                    break;
                case 'resposta-longa':
                    Me.AdicionarEtapa(new EtapaRespostaLongaControl(JSCore, $, MTR));
                    break;
                case 'escolha-unica':
                    Me.AdicionarEtapa(new EtapaEscolhaUnicaControl(JSCore, $, MTR));
                    break;
                case 'multipla-escolha':
                    Me.AdicionarEtapa(new EtapaMultiplaEscolhaControl(JSCore, $, MTR));
                    break;
                case 'resposta-pontuacao':
                    Me.AdicionarEtapa(new EtapaRespostaPontuacaoControl(JSCore, $, MTR));
                    break;
                case 'resposta-classificacao':
                    Me.AdicionarEtapa(new EtapaRespostaClassificacaoControl(JSCore, $, MTR));
                    break;
                case 'resposta-data':
                    Me.AdicionarEtapa(new EtapaRespostaDataControl(JSCore, $, MTR));
                    break;
                case 'resposta-hora':
                    Me.AdicionarEtapa(new EtapaRespostaHoraControl(JSCore, $, MTR));
                    break;
                case 'resposta-texto':
                    Me.AdicionarEtapa(new EtapaRespostaTextoControl(JSCore, $, MTR));
                    break;
                case 'resposta-imagem':
                    Me.AdicionarEtapa(new EtapaRespostaImagemControl(JSCore, $, MTR));
                    break;
            }

        },
        AdicionarEtapa: (EtapaControl, Dados = null) => {

            if (Me.ChecarEhEtapaBloqueada()) return;

            _Priv.Etapas.push(EtapaControl);

            Me.InserirSnippet(EtapaControl, Dados);
            EtapaControl.RenderIn($('#MVProps_Props'), Me.OnEstapaRenderizada);

            _Priv.CurrentEtapa = EtapaControl;
            EtapaControl.Ativar();
        },
        TrocarPropsView: (ShowViewSelector) => {

            const $ShowView = $(ShowViewSelector);

            const ShowEmpty = $ShowView[0].id === 'MVProps_NoProps';

            $('#MVProps .js-mvview').addClass('d-none');

            if (!ShowEmpty) {
                $('#MVProps_NoProps').addClass('d-none');
                $ShowView.removeClass('d-none');
            } else {
                $('#MVProps_NoProps').removeClass('d-none');
            }

            $('#BtnExcluirEtapa').toggleClass('disabled', ShowEmpty);
            $('#BtnSalvarControle').toggleClass('disabled', ShowEmpty);

        },
        OnEstapaRenderizada: (Opts) => {

            const $Cur = $('#EtapasContainer .etapa-snippet').removeClass('active').filter(`[data-cnt-id="${Opts.instance.ID}"]`);
            $Cur.addClass('active').on('click', Me.SelecionarEtapa);

            Me.TrocarPropsView($('#MVProps_Props'));
        },
        OnControleBloqueado: () => {
            $('#BtnVisualizar').addClass('disabled');
        },
        OnControleLiberado: () => {
            $('#BtnVisualizar').removeClass('disabled');
        },
        InserirSnippet: (EtapaControl, Dados) => {

            const $Tpl = $($('#Tpl_snippet')[0].content.cloneNode(true));

            $('.etapa-snippet', $Tpl)[0].dataset.cntId = EtapaControl.ID;

            const EtapaInfo = EtapaControl.EtapaInfo;

            $('.js-snippet-icon', $Tpl).addClass(EtapaInfo.icon);
            $('.js-snippet-tipo', $Tpl).text(EtapaInfo.tipo);

            if (Dados) $('.js-snippet-nome', $Tpl).text(Dados.titulo);

            $('#EtapasContainer').append($Tpl);



            $('.etapa-snippet', $Tpl).on('click', Me.OnEtapaSelecionada);

        },
        ChecarEhEtapaBloqueada: () => {

            if (!_Priv.CurrentEtapa) return false;
            return _Priv.CurrentEtapa.Bloqueada;
        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'controle_bloqueado':
                    Me.OnControleBloqueado();
                    break;
                case 'controle_desbloqueado':
                    Me.OnControleLiberado();
                    break;
                case 'salvar_etapa':
                    Me.SalvarEtapa(Ctx);
                    break;

            }
        },
        SalvarControle: () => {

            if (!_Priv.CurrentEtapa.Salvar()) return;
            MTR.DesbloquearControles();

        },
        SalvarEtapa: (EtapaData) => {

            const HasData = _Priv.EtapaData.some(X => X.id === EtapaData.id);
            if (!HasData) {
                _Priv.EtapaData.push(EtapaData);
            } else {

                const Idx = _Priv.EtapaData.findIndex(X => X.id === EtapaData.id);
                _Priv.EtapaData[Idx] = EtapaData;
            }

            Me.AtualizarTituloSnippet(EtapaData);

        },
        OnEtapaSelecionada: (e) => {

            if (e.target.classList.contains('handle') || $(e.target).closest('.handle').length > 0) return;

            if (Me.ChecarEhEtapaBloqueada()) return;

            //var hasData = _Priv.EtapaData.some(X => X.ID === e.currentTarget.dataset.cntId);
            //if (!hasData) return;

            //const Idx = _Priv.EtapaData.findIndex(X => X.ID === e.currentTarget.dataset.cntId);
            //_Priv.EtapaData[Idx];

        },
        AtualizarTituloSnippet: (DadosEtapa) => {

            const Snippet = $(`#EtapasContainer .etapa-snippet[data-cnt-id="${DadosEtapa.id}"]`);
            $('.js-snippet-nome', Snippet).text(DadosEtapa.titulo);

        },
        ExcluirEtapa: async () => {

            const Ret = await JSCore.Popup.ConfirmAsync('Deseja realmente excluir esta etapa da pesquisa?', 'Excluir Etapa', null, 1);
            if (!Ret.Confirmado) return;

            const Idx = _Priv.Etapas.findIndex(X => X.ID === _Priv.CurrentEtapa.ID);

            _Priv.Etapas.splice(Idx, 1);
            _Priv.EtapaData.splice(Idx, 1);

            $(`#EtapasContainer .etapa-snippet[data-cnt-id="${_Priv.CurrentEtapa.ID}"]`).remove();
            _Priv.CurrentEtapa = null;

            if (_Priv.Etapas.length > 1) {
                Me.SelecionarEtapa(1);
                return;
            } else {
                Me.TrocarPropsView('#MVProps_NoProps');
            }

        },
        SelecionarEtapa: (Params) => {

            let ID = '';

            if (typeof Params === 'object') {
                if (Params.target.classList.contains('handle') || $(Params.target).closest('.handle').length > 0) return;
                ID = Params.currentTarget.dataset.cntId;
            } else {
                ID = $('.etapa-snippet')[parseInt(Params) - 1].dataset.cntId;
            }


            if (Me.ChecarEhEtapaBloqueada()) {
                JSCore.Popup.Toast.Info('É preciso salvar a etapa atual antes de prosseguir.', 'Salvar etapa');
                return;
            }

            const Cnt = _Priv.Etapas.find(X => X.ID === ID);

            Cnt.RenderIn($('#MVProps_Props'), (Dados) => {

                Cnt.CarregarDados(null);
                $('#EtapasContainer .etapa-snippet').removeClass('active').filter(`[data-cnt-id="${Dados.id}"]`).addClass('active');

                _Priv.CurrentEtapa = Cnt;
                Me.OnControleLiberado();

            });

        },
        IniciarVisualizacao: async (e) => {

            const EndPoint = JSCore.API.MapEndPoint(`/v1/pesquisas/etapas/criarpreview`);

            JSCore.API.PostJson(EndPoint,
                _Token,
                await Me.ObterPreviewDataParams(),
                () => {
                    return {
                        Btn: e.currentTarget,
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),

                    }
                },
                (Sucesso, Dados, ExData) => {

                    ExData.Btn.spin.stop();
                    //ExData.Locker.UnLock();

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    JSCore.Popup.Modal.Show('#MdlPreview', true, () => { Me.SetarFramePreview(Dados.previewid) });

                });


        },
        ObterPreviewDataParams: async () => {

            const Data = _Priv.CurrentEtapa.ObterJson();

            const PLogo = $('#PesquisaLogo')[0];
            const ILogo = $('#LogoImg')[0];

            if (PLogo.files.length > 0) {

                const LogoRet = await Me.ObterBase64(PLogo);
                Data.Logo = LogoRet.Base64String;

            } else if (ILogo.src?.length > 0 && $(ILogo).is(':visible')) {
                Data.Logo = ILogo.src;
            } else {
                Data.Logo = null;
            }

            Data.Footer = $('#txtRodape').val().trim();

            return Data;

        },
        ObterBase64: (FiledInput) => {

            return new Promise((resolve, reject) => {

                const File = FiledInput.files[0];
                if (!File) reject('Sem arquivos');

                const Reader = new FileReader();

                Reader.onload = function (evt) {

                    resolve({
                        Base64String: evt.target.result
                    });

                };
                Reader.readAsDataURL(File);

            });

        },

        SetarFramePreview: (PreviewID) => {
            $('#IFramePreview')[0].src = `/nps/preview/${PreviewID}`;

        },
        OnPreviewModeClick: (e) => {

            if (e.currentTarget.dataset.iframeClass === '') {
                $('#IFramePreview').removeClass('mobile');
            } else {
                $('#IFramePreview').addClass('mobile');
            }

            $('.preview-sel').removeClass('preview-sel');
            $(e.currentTarget).addClass('preview-sel');
        },
        ObterQuantEtapas: () => {
            return $('.etapa-snippet').length;
        },
        ObterJson: () => {
            return _Priv.EtapaData;
        },
        Carregar: async (JDados) => {


            _Priv.EtapaData = JDados;

            //const Idx = _Priv.EtapaData.findIndex(X => X.ID === e.currentTarget.dataset.cntId);
            //console.log(_Priv.EtapaData[Idx]);

            JDados.forEach((o) => {

                let Cnt = null;

                switch (o.tipo.toLowerCase().replace(' ', '-')) {
                    case 'resposta-curta':
                        Cnt = new EtapaRespostaCurtaControl(JSCore, $, MTR, o);
                        break;
                    case 'resposta-longa':
                        Cnt = new EtapaRespostaLongaControl(JSCore, $, MTR, o);
                        break;
                    case 'escolha-única':
                        Cnt = new EtapaEscolhaUnicaControl(JSCore, $, MTR, o);
                        break;
                    case 'multipla-escolha':
                        Cnt = new EtapaMultiplaEscolhaControl(JSCore, $, MTR, o);
                        break;
                    case 'pontuação':
                        Cnt = new EtapaRespostaPontuacaoControl(JSCore, $, MTR, o);
                        break;
                    case 'classificação':
                        Cnt = new EtapaRespostaClassificacaoControl(JSCore, $, MTR, o);
                        break;
                    case 'data':
                        Cnt = new EtapaRespostaDataControl(JSCore, $, MTR, o);
                        break;
                    case 'hora':
                        Cnt = new EtapaRespostaHoraControl(JSCore, $, MTR, o);
                        break;
                    case 'texto':
                        Cnt = new EtapaRespostaTextoControl(JSCore, $, MTR, o);
                        break;
                    case 'imagem':
                        Cnt = new EtapaRespostaImagemControl(JSCore, $, MTR, o);
                        break;
                }

                Me.AdicionarEtapa(Cnt, o);
                _Priv.CurrentEtapa = null;

            });

            Me.SelecionarEtapa({
                target: $('.etapa-snippet')[0],
                currentTarget: $('.etapa-snippet')[0]
            });


        }


    };

    // Retorno de Objeto
    const _Pesquisas = {
        OnEvento: Me.OnEvento,
        QuantEtapas: Me.ObterQuantEtapas,
        ObterJson: Me.ObterJson,
        Carregar: Me.Carregar

    };

    MTR.Acoplar(_Pesquisas);

    Me.Init();

    return _Pesquisas;
}
