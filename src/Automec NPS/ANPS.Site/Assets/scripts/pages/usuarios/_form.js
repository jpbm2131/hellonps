'use strict';
const UserFormControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    const _Token = JSCore.API.Token;


    let ENUM_EXCLUSIVIDADE_USERNAME = {};

    (function (Enum) {
        Enum[Enum['UNICO'] = 1] = 'UNICO';
        Enum[Enum['DUPLICADO_CLIENTE'] = 2] = 'DUPLICADO_CLIENTE';
        Enum[Enum['DUPLICADO_GLOBAL'] = 3] = 'DUPLICADO_GLOBAL';
        Enum.Equals = (EnumVal, CompareVal) => {
            if (Array.isArray(EnumVal)) return EnumVal.some(x => Enum.Equals(x, CompareVal));
            EnumVal = isNaN(EnumVal) ? parseInt(Enum[EnumVal]) : parseInt(EnumVal);
            CompareVal = isNaN(CompareVal) ? parseInt(Enum[CompareVal]) : parseInt(CompareVal);
            return EnumVal === CompareVal;
        }
    })(ENUM_EXCLUSIVIDADE_USERNAME);

    let ENUM_UITIPO = {};

    (function (Enum) {
        Enum[Enum['CADASTRO'] = 0] = 'CADASTRO';
        Enum[Enum['EDICAO'] = 1] = 'EDICAO';
        Enum[Enum['IDLE'] = 2] = 'IDLE';
        Enum[Enum['VISUALIZANDO'] = 3] = 'VISUALIZANDO';
        Enum.Equals = (EnumVal, CompareVal) => {
            if (Array.isArray(EnumVal)) return EnumVal.some(x => Enum.Equals(x, CompareVal));
            EnumVal = isNaN(EnumVal) ? parseInt(Enum[EnumVal]) : parseInt(EnumVal);
            CompareVal = isNaN(CompareVal) ? parseInt(Enum[CompareVal]) : parseInt(CompareVal);
            return EnumVal === CompareVal;
        }
    })(ENUM_UITIPO);

    const _Priv = {
        CurOperadorID: null,
        UIModo: ENUM_UITIPO.IDLE,
        EhMaster: false
    }

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#BtnSalvar').on('click', Me.Salvar);
            $('#BtnEditar').on('click', Me.IniciarEdicao);
            $('#TxtEmail').on('blur', Me.OnUsernameAlterado);
            $('#chkBloqueado').on('change', Me.OnBloqueado);
            $('#LnkCancelForm').on('click', Me.OnCancelTipo);
            $('#BtnResetarSenha').on('click', Me.IniciarResetSenha);
        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'iniciar_novo_cadastro':
                    _Priv.CurOperadorID = null;
                    Me.IniciarCadastro();
                    break;
                case 'visualizar_operador':                 //Aqui ocorre que o operador já está carregado (após cadastro por exemplo)
                    _Priv.CurOperadorID = Ctx.OperadorID;
                    Me.CarregarForm(Ctx);
                    Me.MudarUI(ENUM_UITIPO.VISUALIZANDO);
                    break;
                case 'exibir_operador':                     //Aqui o operador precisa ser carregado
                    Me.CarregarOperador(Ctx.operadorID);
                    break;

                case 'estado_alterado':
                    Me.BloquearDesbloquearPeloEstado(Ctx);
                    break;

            }
        },
        IniciarCadastro: () => {

            const TxtEmail = $('#TxtEmail')[0];

            TxtEmail.dataset.ignorarId = '0';
            TxtEmail.dataset.ultimoemail = '';

            $('#FormCardHeader h6').text('Cadastrar novo usuário');
            $('#BtnSalvar .ladda-label').text('Concluir cadastro');

            $('#TxtNome').val('')[0].focus();
            $('#TxtEmail').val('')[0].dataset.ultimoemail = '';
            $('#chkBloqueado').prop('checked', false);
            $('#CmbClasseDeAcesso')[0].selectedIndex = 0;

            $('.js-prm-list input').prop('checked', false);

            Me.MudarUI(ENUM_UITIPO.CADASTRO);

        },
        IniciarEdicao(e) {

            Me.MudarUI(ENUM_UITIPO.EDICAO);

            $('#CmbClasseDeAcesso, #chkBloqueado').prop('disabled', (_Priv.CurOperadorID === window.curOperadorID) || _Priv.EhMaster);
            $('.js-prm-list input').prop('disabled', (_Priv.CurOperadorID === window.curOperadorID) || _Priv.EhMaster);

        },
        Salvar: (e) => {

            if (!Validador.Validar('#VForm')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            const Metodo = (_Priv.UIModo === ENUM_UITIPO.CADASTRO || (!_Priv.CurOperadorID)) ? JSCore.API.PostJson : JSCore.API.PutJson;

            const EndPoint = JSCore.API.MapEndPoint(
                _Priv.UIModo === ENUM_UITIPO.CADASTRO || (!_Priv.CurOperadorID)
                    ? `/v1/identidades/usuario`
                    : `/v1/identidades/usuario/${_Priv.CurOperadorID}`
            );


            Metodo(EndPoint,
                _Token,
                Me.ObterParametros(),
                () => {
                    return {
                        Btn: e.currentTarget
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

                    if (!_Priv.CurOperadorID) {
                        _Priv.CurOperadorID = Dados.registroID;
                        Me.MudarUI(ENUM_UITIPO.EDICAO);
                        MTR.UsuarioCadastrado(Dados);
                        JSCore.Popup.Toast.Sucesso('O novo usuário foi cadastrado');
                        JSCore.Popup.Toast.Alerta('Para o primeiro acesso <span class="fw-semibold">usar o e-mail de username como senha</span>.<br/>O sistema irá solicitar a definição de e-mail no primeiro acesso.', 'Primeiro Acesso - Atenção!', { timeout: false });
                    } else {
                        MTR.UsuarioAlterado(Dados);
                        JSCore.Popup.Toast.Sucesso('O novo usuário foi alterado');
                    }



                });

        },
        OnUsernameAlterado: (e) => {

            if (e.currentTarget.value.length === 0) return;

            if (e.currentTarget.dataset.ultimoemail === e.currentTarget.value.toLowerCase()) return;

            if (!Me.EhEmail(e.currentTarget.value)) return;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/identidades/checarusername?Username=${encodeURIComponent(e.currentTarget.value)}&ignorarparaid=${e.currentTarget.dataset.ignorarId}`);

            JSCore.API.Get(EndPoint,
                _Token,
                () => {

                    $(e.currentTarget).addClass('form-control-feedback-end');
                    e.currentTarget.dataset.ultimoemail = e.currentTarget.value.toLowerCase();

                    return {
                        Input: e.currentTarget
                    }
                },
                (Sucesso, Dados, ExData) => {

                    const $Input = $(ExData.Input);

                    $Input.removeClass('form-control-feedback-end');

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;
                    if (ENUM_EXCLUSIVIDADE_USERNAME.Equals(Dados.verificacao.valor, ENUM_EXCLUSIVIDADE_USERNAME.UNICO)) {

                        $Input.removeClass('is-invalid');
                        $('#UsernameFeedback')
                            .addClass('d-none')
                            .css('display', null);

                        ExData.Input.dataset.usernameValido = 'true';
                        return;
                    }

                    ExData.Input.dataset.usernameValido = false;
                    let MensagemErro = 'Nome de usuário em uso';

                    if (ENUM_EXCLUSIVIDADE_USERNAME.Equals(Dados.verificacao.valor, ENUM_EXCLUSIVIDADE_USERNAME.DUPLICADO_GLOBAL)) {
                        JSCore.Popup.Alert('<div>Este nome de usuário não pode ser cadastrado manualmente pois está reservado na plataforma.</div><div class="mt-2">Se desejar realmente usar este e-mail para o usuário, solicite o cadastro ao administrador do sistema.</div>', 'Nome de usuário reservado');
                        MensagemErro = 'Nome de usuário indisponível';
                    }

                    ExData.Input.dataset.validatorErrorMsg = MensagemErro;
                    $Input.addClass('is-invalid');

                    $('#UsernameFeedback').text(MensagemErro)
                        .removeClass('d-none')
                        .addClass('validacao-feedback invalid-feedback')
                        .css('display', 'block');

                });

        },
        EhEmail: (Valor) => {
            const Re = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
            return Re.test(Valor);
        },
        ObterParametros: () => {

            const Ret = {
                nome: $('#TxtNome').val(),
                username: $("#TxtEmail").val().toLowerCase().trim(),
                classeDeAcesso: parseInt($('#CmbClasseDeAcesso').val()),
                bloqueado: $('#chkBloqueado').is(':checked')
            }

            Ret.permissoesIDs = $('.js-perm-item:checked').get().map(X => parseInt(X.value));
            Ret.proibicoesIDs = $('.js-proib-item:checked').get().map(X => parseInt(X.value));

            return Ret;
        },
        OnBloqueado: async (e) => {


            if (!e.currentTarget.checked) return;
            if (!!_Priv.CurOperadorID) return;

            const Result = await JSCore.Popup.ConfirmAsync('Se você criar um usuário bloqueado o sistema não notificará por e-mail a criação.<br>Deseja manter o bloqueio?', 'Atenção', null, 1);
            if (!Result.Confirmado) e.currentTarget.checked = false;

        },
        MudarUI: (EnumUITipo) => {

            switch (EnumUITipo) {
                case (ENUM_UITIPO.CADASTRO):
                    $('#BtnSalvar>.ladda-label').text('Concluir cadastro').parent()[0].dataset.action = 'Salvar';
                    $('#FormFooter>.js-editing').removeClass('d-none');
                    $('#FormFooter>.js-viewing').addClass('d-none');
                    $('#BtnResetarSenha').addClass('d-none');
                    setTimeout(() => { $('#TxtNome')[0].focus() }, $('#TxtNome').is(':visible') ? 300 : 1100);
                    break;
                case (ENUM_UITIPO.EDICAO):
                    $('#BtnSalvar>.ladda-label').text('Salvar alterações').parent()[0].dataset.action = 'Salvar';
                    $('#FormFooter>.js-editing').removeClass('d-none');
                    $('#FormFooter>.js-viewing').addClass('d-none');
                    $('#BtnResetarSenha').removeClass('disabled d-none');
                    setTimeout(() => {
                        const El = $('#TxtNome')[0];
                        El.focus();
                        El.select();
                    }, 300);
                    break;
                case (ENUM_UITIPO.VISUALIZANDO):
                    $('#BtnSalvar>.ladda-label').text('Alterar cadastro').parent()[0].dataset.action = 'Editar';
                    $('#FormFooter>.js-editing').addClass('d-none');
                    $('#FormFooter>.js-viewing').removeClass('d-none');
                    $('#BtnResetarSenha').addClass('disabled');
                    break;
                case (ENUM_UITIPO.IDLE):
                    $('#FormFooter>.js-editing').addClass('d-none');
                    $('#FormFooter>.js-viewing').removeClass('d-none');
                    $('#BtnResetarSenha').addClass('disabled');
                    break;
            }

            MTR.EstadoAlterado({
                valor: EnumUITipo,
                tipo: ENUM_UITIPO[EnumUITipo].toString()
            });

            _Priv.UIModo = ENUM_UITIPO[EnumUITipo];

        },
        OnCancelTipo: async (e) => {

            const Ret = await JSCore.Popup.ConfirmAsync('Deseja cancelar a operação?', 'Cancelar', null, 1);
            if (!Ret.Confirmado) return;

            if (!_Priv.CurOperadorID) {
                Me.MudarUI(ENUM_UITIPO.IDLE);
                return;
            }

            Me.MudarUI(ENUM_UITIPO.VISUALIZANDO);
        },
        CarregarForm: (Dados) => {

            const TxtEmail = $('#TxtEmail').val(Dados.username)[0];

            TxtEmail.dataset.ultimoemail = Dados.username;
            TxtEmail.dataset.ignorarId = Dados.registroID;
            TxtEmail.dataset.usernameValido = 'true';

            $('#TxtNome').val(Dados.nome);
            $('#chkBloqueado').prop('checked', Dados.bloqueado);
            JSCore.Combos.SelectID('#CmbClasseDeAcesso', Dados.classeDeAcesso.valor);

            $('.js-prm-list input').prop('checked', false);

            Me.DefinirPermSwitchs($('.js-permissoes input').get(), Dados.permissoes.map(X => X.permissaoID));
            Me.DefinirPermSwitchs($('.js-proibicoes input').get(), Dados.proibicoes.map(X => X.permissaoID));

        },
        DefinirPermSwitchs: (Inputs, Ids) => {
            if (Ids.length === 0) return;

            Inputs.forEach(o => {

                o.checked = (Ids.some(Y => Y === parseInt(o.value)));

            });

        },
        CarregarOperador: (OperadorID) => {


            const EndPoint = JSCore.API.MapEndPoint(`/v1/identidades/usuario/${OperadorID}`);

            JSCore.API.Get(EndPoint,
                _Token,
                null,
                (Sucesso, Dados, ExData) => {

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    _Priv.CurOperadorID = Dados.registroID;
                    _Priv.EhMaster = Dados.classeDeAcesso.tipo === 20;

                    Me.CarregarForm(Dados);
                    Me.MudarUI(ENUM_UITIPO.VISUALIZANDO);


                });

        },
        BloquearDesbloquearPeloEstado: (Estado) => {

            const Bloqueado = Estado.valor === ENUM_UITIPO.VISUALIZANDO || Estado.valor === ENUM_UITIPO.IDLE;
            $('#MView_Form input, #MView_Form select').prop('disabled', Bloqueado);

        },
        IniciarResetSenha: async (e) => {

            const Confirmado = await JSCore.Popup.ConfirmAsync("Deseja realmente resetar a senha do usuário", "Reset de Senha", 1);
            if (!Confirmado.Confirmado) {
                JSCore.Utils.LaddaStop('#BtnResetarSenha');
                return;
            };


            const EndPoint = JSCore.API.MapEndPoint(`/v1/identidades/usuario/${_Priv.CurOperadorID}/senha/reset`);

            JSCore.API.Get(EndPoint,
                _Token,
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
                    JSCore.Popup.Toast.Sucesso('O reset da senha foi feito. As intruções foram enviadas ao e-mail do usuário');

                });

        }

    };

    // Retorno de Objeto
    const _UserForm = {
        OnEvento: Me.OnEvento

    };

    MTR.Acoplar(_UserForm);

    Me.Init();

    return _UserForm;
}
