'use strict';
const LoginControl = function (JSCore, $, AutoInit = true) {

    const LOCAL_STORAGE_KEY = 'Tokens';
    const _Token = App.ObterToken;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#BtnLogin').on('click', Me.EfetuarLogin);
        },
        EfetuarLogin: (e) => {

            if (!Validador.Validar('Form')) {
                JSCore.Utils.LaddaStop('#BtnLogin');
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(`/v1/auth/login`);

            JSCore.API.PostForm(EndPoint,
                null,
                {
                    usuario: $('#txtUsername').val(),
                    senha: $('#txtSenha').val()
                },
                () => {
                    return {
                        Btn: e.currentTarget,
                        //Locker = JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),
                    }
                },
                (sucesso, dados, exData) => {



                    if (!sucesso) {

                        exData.Btn.spin.stop();

                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) dados = dados.payload;

                    JSCore.API.StoreToken(dados.token, dados.expiracao);
                    document.cookie = 'mca=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';

                    if (dados.cliente) {
                        window.location.href = '/';
                    } else {
                        window.location.href = '/auth/escoposel';
                    }


                });

        }
    };

    // Retorno de Objeto
    const _Login = {
        Init: Me.Init,
    };



    if (AutoInit) Me.Init();

    return _Login;
}

JSCore.Pronto((JSCore, $) => {
    window.Login = new LoginControl(JSCore, $);
});
