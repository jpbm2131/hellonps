'use strict';
const MdlGatilhosControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.Gatilhos;
    const _Token = JSCore.API.Token;

    const _Priv = {
        DataBuffer: null
    }

    const Me = {
        Init: () => {
            Me.CarregarBuffer();
            Me.IniciarTagiFys();
            Me.BindEvents();
            Me.AtualizarContadores();
        },
        BindEvents: () => {

            $('.js-btn-gatilho-save').on('click', Me.SalvarGatilho);
            $('.js-etapa-tab-item').on('show.bs.tab', Me.OnTabChange);
            $('.js-btn-gatilho-memoria').on('click', Me.OnMemoriaClick);

        },
        CarregarBuffer: () => {

            _Priv.DataBuffer = JSON.parse($('#JsonGatilhos').text());

        },
        IniciarTagiFys: () => {

            const Opers = JSON.parse($('#JsonOperadores').text()).map(X => {
                X.value = X.Nome;
                return X;
            });

            const Els = $('#MdlGatilhos input.js-tagify').get();
            Els.forEach((o) => {

                o.tagify = new Tagify(o, {
                    tagTextProp: 'Email',
                    whitelist: Opers,
                    dropdown: {
                        maxItems: 25,           // <- mixumum allowed rendered suggestions
                        classname: 'tags-look', // <- custom classname for this dropdown, so it could be targeted
                        enabled: 0,             // <- show suggestions on focus
                        closeOnSelect: false,    // <- do not hide the suggestions dropdown once an item has been selected
                        searchKeys: ['Nome', 'Email']
                    }
                });

            });

        },
        SalvarGatilho: (e) => {

            const Tipo = e.currentTarget.dataset.etapaTipo;
            const EtapaID = e.currentTarget.dataset.etapaId;

            const VForm = $(e.currentTarget).closest('.tab-pane');

            if (!Validador.Validar(VForm)) {

                Me.ValidarEmails(VForm);

                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            if (!Me.ValidarEmails(VForm)) {

                Me.ValidarSelecaoDeEscolha(VForm, Tipo);
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            if (!Me.ValidarSelecaoDeEscolha(VForm, Tipo)) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            Me.AtualizarDados(e, EtapaID, Me.ObterSetupDoForm(VForm, Tipo));

        },
        ValidarEmails: (VForm) => {

            const Emails = $('input.js-tagify', VForm)[0].tagify.value;
            if (!Emails || Emails.length === 0) {
                $('.js-tagify', VForm).removeClass('is-valid').addClass('is-invalid');
                $('.js-tagify-feedback', VForm).text('Informe o um ou mais destinos').removeClass('d-none');
                return false;
            }

            $('.js-tagify', VForm).removeClass('is-invalid').addClass('is-valid');
            $('.js-tagify-feedback').addClass('d-none');
            return true;
        },
        AtualizarDados: (e, EtapaID, Setup) => {


            Me.AtualizarDataBuffer(EtapaID, Setup);

            const CurrentSlot = Object.prototype.hasOwnProperty.call(Setup, 'Slot') ? Setup.Slot - 1 : 0;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/campanhas/campanha/${window.appConfigs.campanhaID}/gatilhos`);

            JSCore.API.PutJson(EndPoint,
                _Token,
                _Priv.DataBuffer,
                () => {
                    return {
                        Btn: e.currentTarget,
                        CurrentSlot: CurrentSlot,
                        EtapaID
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

                    if (ExData.CurrentSlot > 0 && ExData.CurrentSlot < 4) {
                        $(`label[for="memoria_${ExData.EtapaID}-${ExData.CurrentSlot + 1}"`).removeClass('disabled');
                    }

                    const TotalGatilhos = _Priv.DataBuffer.reduce((a, c) => a + c.Setups.length, 0);

                    MTR.GatilhosAtualizados({ QuantGatilhos: TotalGatilhos });
                    Me.AtualizarContadores();

                    JSCore.Popup.Toast.Sucesso('Gatilho salvo');

                });

        },
        ObterSetupDoForm: (VForm, EtapaTipo) => {

            function ObterDataObj(VForm) {
                switch (JSCore.Utils.Normalizar(EtapaTipo)) {
                    case 'resposta longa': return Me.ObterDoForm_RespostaLonga(VForm);
                    case 'classificacao': return Me.ObterDoForm_Classificacao(VForm);
                    case 'pontuacao': return Me.ObterDoForm_Pontuacao(VForm);
                    case 'multipla escolha': return Me.ObterDoForm_MultEscolha(VForm);
                    case 'escolha unica': return Me.ObterDoForm_EscolhaUnica(VForm);
                    default: throw new Error("Não suportado para este tipo");
                }
            }

            const Ret = ObterDataObj(VForm);

            Ret.Emails = $('input.js-tagify', VForm)[0].tagify.value.map(x => x.Email);

            return Ret;
        },
        ObterDoForm_RespostaLonga: (VForm) => {

            return {
                TextoMinimo: parseInt($('.js-quant-chars', VForm).val())
            }

        },
        ObterDoForm_Classificacao: (VForm) => {

            return {
                Estrelas: parseInt($('.js-cmb-estrelas', VForm).val()),
                Slot: parseInt($('.js-btn-gatilho-memoria:checked', VForm).val())
            }

        },
        ObterDoForm_Pontuacao: (VForm) => {

            return {
                Criterio: parseInt($('.js-criterio', VForm).val()),
                Nota: parseInt($('.js-nota', VForm).val()),
                Slot: parseInt($('.js-btn-gatilho-memoria:checked', VForm).val())
            }

        },
        ObterDoForm_MultEscolha: (VForm) => {

            return {
                Opcoes: $('input[type="checkbox"]:checked', VForm).map((_, o) => {
                    return Me.htmlDecode(o.value);
                }).toArray(),
                Slot: parseInt($('.js-btn-gatilho-memoria:checked', VForm).val())
            }

        },
        ObterDoForm_EscolhaUnica: (VForm) => {

            return {
                Opcoes: $('input[type="checkbox"]:checked', VForm).map((_, o) => {
                    return Me.htmlDecode(o.value);
                }).toArray(),
                Slot: parseInt($('.js-btn-gatilho-memoria:checked', VForm).val())
            }

        },
        ValidarSelecaoDeEscolha: function (VForm, EtapaTipo) {

            const Etapa = JSCore.Utils.Normalizar(EtapaTipo);
            if (Etapa !== 'escolha unica' && Etapa !== 'multipla escolha') return true;

            const NaoSels = $('input[type="checkbox"]:checked', VForm);
            const Valido = NaoSels.length > 0;

            $('input[type="checkbox"]', VForm).toggleClass('is-valid', Valido).toggleClass('is-invalid', !Valido);
            $('.js-opts-feedback', VForm).toggleClass('d-none', Valido);

            return Valido;
        },
        htmlDecode: (Input) => {
            const E = document.createElement('textarea');
            E.innerHTML = Input;
            return E.value;
        },
        AtualizarDataBuffer: function (EtapaID, Setup) {

            if (!EtapaID) throw new Error('EtapaID obrigatório');
            if (!Setup || typeof Setup !== 'object') throw new Error('Setup inválido');

            const HasSlot = Object.prototype.hasOwnProperty.call(Setup, 'Slot');

            // localiza grupo existente
            let Group = _Priv.DataBuffer.find(X => X && X.GatilhoEtapaID === EtapaID);
            if (!Group) {
                Group = { GatilhoEtapaID: EtapaID, Setups: [] };
                _Priv.DataBuffer.push(Group);
            }

            // busca setup existente dentro do grupo
            const Index = Group.Setups.findIndex(X =>
                X &&
                (HasSlot
                    ? Object.prototype.hasOwnProperty.call(X, 'Slot') && X.Slot === Setup.Slot
                    : !Object.prototype.hasOwnProperty.call(X, 'Slot'))
            );

            if (Index >= 0) Group.Setups[Index] = Setup;
            else Group.Setups.push(Setup);


        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'nome_evento':
                    //Operação
                    break;
            }
        },
        AtualizarContadores: () => {

            const Dados = _Priv.DataBuffer;

            Dados.forEach((o) => {

                const $Badge = $('#Badge_' + o.GatilhoEtapaID);

                if (o.Setups.length === 0) {
                    $(`#memoria_${o.GatilhoEtapaID}-2`).next().addClass('disabled');
                    $(`#memoria_${o.GatilhoEtapaID}-3`).next().addClass('disabled');
                    $Badge.text('0');
                    return;
                }

                if (o.Setups.length === 1) {
                    $(`#memoria_${o.GatilhoEtapaID}-2`).next().removeClass('disabled');
                    $(`#memoria_${o.GatilhoEtapaID}-3`).next().addClass('disabled');
                    $Badge.text('1');
                    return;
                }

                $(`#memoria_${o.GatilhoEtapaID}-2`).next().removeClass('disabled');
                $(`#memoria_${o.GatilhoEtapaID}-3`).next().removeClass('disabled');
                $Badge.text(o.Setups.length);

            });



        },
        OnTabChange: (e) => {

            const EtapaID = event.target.dataset.etapaid;
            const Etapa = _Priv.DataBuffer.filter(X => X.GatilhoEtapaID === EtapaID)[0];

            Me.AtualizarContadores();

            const Btn = $(`#memoria_${EtapaID}-1`).prev();
            if (Btn.length > 0) Btn[0].checked = true;

            Me.CarregarEtapa(EtapaID, 0);
        },
        CarregarEtapa: (EtapaID, Index) => {

            const Etapa = _Priv.DataBuffer.filter(X => X.GatilhoEtapaID === EtapaID)[0];
            const VForm = $(`#Etapa_gtlh_tab_${EtapaID}`);

            if (!Etapa.Setups[Index]) Me.ResetForm(VForm);

            const $MemoriaBtn = $(`#memoria_${Etapa.GatilhoEtapaID}-${Index + 1}`);
            if ($MemoriaBtn.length > 0) $MemoriaBtn[0].checked = true;

            switch (JSCore.Utils.Normalizar(Etapa.Tipo)) {
                case 'resposta longa': return Me.Carregar_RespostaLonga(Etapa.Setups[0], VForm);
                case 'classificacao': return Me.Carregar_Classificacao(Etapa.Setups[Index], VForm);
                case 'pontuacao': return Me.Carregar_Pontuacao(Etapa.Setups[Index], VForm);
                case 'multipla escolha': return Me.Carregar_MultEscolha(Etapa.Setups[Index], VForm);
                case 'escolha unica': return Me.Carregar_EscolhaUnica(Etapa.Setups[Index], VForm);
                default: throw new Error('Não suportado para este tipo');
            }

        },
        ResetForm: (VForm) => {

            $('select', VForm).each((_, o) => o.selectedIndex = 0);
            $('input[type="checkbox"]', VForm).prop('checked', false);
            $('input.js-tagify', VForm)[0].tagify.removeAllTags();

        },
        Carregar_RespostaLonga: (Setup, VForm) => {

            if (!Setup) return;

            $('.js-quant-chars', VForm).val(Setup.TextoMinimo);

            Me.InserirEmails(VForm, Setup.Emails);

        },
        Carregar_Classificacao: (Setup, VForm) => {

            if (!Setup) return;

            JSCore.Combos.SelecionarPeloValue($('.js-cmb-estrelas', VForm), Setup.Estrelas);

            Me.InserirEmails(VForm, Setup.Emails);

        },
        Carregar_Pontuacao: (Setup, VForm) => {

            if (!Setup) return;

            JSCore.Combos.SelecionarPeloValue($('.js-nota', VForm), Setup.Nota);
            JSCore.Combos.SelecionarPeloValue($('.js-criterio', VForm), Setup.Criterio);
            Me.InserirEmails(VForm, Setup.Emails);
        },
        Carregar_MultEscolha: (Setup, VForm) => {

            if (!Setup) return;

            $('input[type="checkbox"]', VForm).each((_, o) => {
                o.checked = Setup.Opcoes.some(X => JSCore.Utils.Normalizar(X) === JSCore.Utils.Normalizar(Me.htmlDecode(o.value)));
            });

            Me.InserirEmails(VForm, Setup.Emails);
        },
        Carregar_EscolhaUnica: (Setup, VForm) => {

            if (!Setup) return;

            $('input[type="checkbox"]', VForm).each((_, o) => {
                o.checked = Setup.Opcoes.some(X => JSCore.Utils.Normalizar(X) === JSCore.Utils.Normalizar(Me.htmlDecode(o.value)));
            });

            Me.InserirEmails(VForm, Setup.Emails);
        },
        InserirEmails: (VForm, Emails) => {

            const Tagfy = $('input.js-tagify', VForm)[0].tagify;
            Tagfy.removeAllTags();
            Tagfy.addTags(Emails);
        },
        OnMemoriaClick: (e) => {
            Me.CarregarEtapa(e.currentTarget.dataset.etapaid, parseInt(e.currentTarget.value) - 1);
        }
    };

    // Retorno de Objeto
    const _Gatilhos = {
        OnEvento: Me.OnEvento


    };

    MTR.Acoplar(_Gatilhos);

    Me.Init();

    return _Gatilhos;
}
