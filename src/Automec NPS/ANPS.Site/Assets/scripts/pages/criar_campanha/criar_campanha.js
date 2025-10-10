
'use strict';
const CriarCampanhaControl = function (JSCore, $) {

    //const _MTR = new CriarCampanhaMTR(JSCore);
    //const _Templates = window.Templates.CriarCampanha;

    const _Token = JSCore.API.Token;

    const _Priv = {
        PesquisaID: 0
    }

    const Me = {
        Init: () => {
            Me.InciarComponentes();
            Me.BindEvents();
        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();
            $('#BtnSelPesquisa').on('click', Me.onBtnSelPesquisaClick);
            $('#BtnAlterarPesquisa').on('click', Me.OnAlterarPesquisa);
            $('#BtnCriarCampanha').on('click', Me.OnCriarCampanhaClick);
            $('#cmbEstabelecimentos').on('change', Me.OnEstabelecimentoChanged);

        },
        InciarComponentes: () => {


            $('#CmbPesquisa').select2({
                language: Select2BR(),
                placeholder: 'selecione'
            }).on('change', Me.PesquisaCmbChanged);

        },
        onBtnSelPesquisaClick: (e) => {

            Me.ExibirView('#MVMain_Campanha');

        },
        PesquisaCmbChanged: (e) => {

            if (isNaN(e.currentTarget.value)) {
                _Priv.PesquisaID = 0;
                $('#BtnSelPesquisa').addClass('disabled');
                return;
            }

            _Priv.PesquisaID = e.currentTarget.value;
            $('#BtnSelPesquisa').removeClass('disabled');
            $('#txtNomePesquisa').val(JSCore.Combos.ObterSelecao(e.currentTarget).text);

        },
        ExibirView: (IDView) => {

            $('.js-view').addClass('d-none');
            $(IDView).removeClass('d-none');

        },
        OnAlterarPesquisa: () => {
            Me.ExibirView('#MVMain_Pesquisa');
        },
        OnCriarCampanhaClick: (e) => {

            if (!Validador.Validar('#VForm')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(`/v1/campanhas/campanha`);

            JSCore.API.PostJson(EndPoint,
                _Token,
                Me.ObterParametros(),
                () => {
                    return {
                        Btn: e.currentTarget,
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),

                    }
                },
                (Sucesso, Dados, ExData) => {


                    //ExData.Locker.UnLock();

                    if (!Sucesso) {
                        ExData.Btn.spin.stop();
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    window.location.href = `/campanha/${Dados.registroID}`;
                    ExData.Btn.spin.stop();

                });
        },
        OnEstabelecimentoChanged: (e) => {

            if (isNaN(e.currentTarget.value)) {
                $('#DptosWrap').addClass('d-none');
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/estabelecimento/${e.currentTarget.value}/departamentos`);

            JSCore.API.Get(EndPoint,
                _Token,
                () => {
                    return {
                        //Btn: e.currentTarget,
                        Locker: JSCore.Lock(e.currentTarget, 'Aguarde', true)

                    }
                },
                (Sucesso, Dados, ExData) => {

                    //ExData.Btn.spin.stop();
                    ExData.Locker.UnLock();

                    if (!Sucesso) {
                        $('#DptosWrap').addClass('d-none');
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    Me.PreencherComboDptos(Dados);
                    $('#DptosWrap').removeClass('d-none');


                });

        },
        PreencherComboDptos: (Dptos) => {

            JSCore.Combos.PreencherCombo('#cmbDepartamentos', Dptos.map(x => {

                return {
                    text: x.nome,
                    value: x.registroID
                }

            }), true);


        },
        ObterParametros: () => {

            return {
                pesquisaid: _Priv.PesquisaID,
                nome: $('#txtNome').val(),
                descricao: $('#txtDescricao').val(),
                departamentoid: $('#cmbDepartamentos').val(),
                validade: $('#TxtValidade').val() > 0 ? $('#TxtValidade').val() : null
            }

        }

    };

    // Retorno de Objeto
    const _CriarCampanha = {
        //OnEvento: Me.OnEvento

    };

    Me.Init();
    return _CriarCampanha;
}

JSCore.Pronto((JSCore, $) => {
    window.CriarCampanha = new CriarCampanhaControl(JSCore, $);
});
