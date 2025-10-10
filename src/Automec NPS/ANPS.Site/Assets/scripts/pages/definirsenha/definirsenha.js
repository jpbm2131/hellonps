
'use strict';
const DefinirSenhaControl = function (JSCore, $) {

    //const _Templates = window.Templates.Campanha;

    const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            //JSCore.Popup.Modal.AutoFocusOnOpen();
            $('#BtnAlterar').on('click', Me.Alterar);
        },
        Alterar: (e) => {

            if (!Validador.Validar('form')) {
                JSCore.Utils.LaddaStop('#BtnAlterar');
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(`/v1/auth/usuario/alterarsenha`);

            const Dados = {
                Senha: $('#txtSenha').val(),
                Confirmacao: $('#txtSenhaConf').val()
            }

            JSCore.API.PatchForm(EndPoint,
                _Token,
                Dados,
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

                    JSCore.API.StoreToken(Dados.novoToken, Dados.expiracao);

                    window.location = '/';

                });

        }
    };

    // Retorno de Objeto
    const _DefinirSenha = {};

    Me.Init();
    return _DefinirSenha;
}

JSCore.Pronto((JSCore, $) => {
    window.DefinirSenha = new DefinirSenhaControl(JSCore, $);
});