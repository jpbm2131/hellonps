
'use strict';
const TrocarSenhaControl = function (JSCore, $) {

    //const _Templates = window.Templates.Campanha;

    const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            //JSCore.Popup.Modal.AutoFocusOnOpen();

            $('#BtnAlterarTrocaSenha').on('click', Me.Alterar);
            $('#LnkTrocaSenha').on('click', Me.TrocarSenha);
        },
        Alterar: (e) => {

            if (!Validador.Validar('form')) {
                JSCore.Utils.LaddaStop('#BtnAlterarTrocaSenha');
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(`/v1/auth/usuario/alterarsenha`);

            const Dados = {
                Senha: $('#txtTrocaSenha').val(),
                Confirmacao: $('#txtTrocaSenhaConf').val()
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
                    JSCore.Popup.Toast.Sucesso('Senha alterada com sucesso.<br>Utilize no próximo login.');
                    JSCore.Popup.Modal.ObterModal('#ModalTrocarSenha').Close()

                });

        },
        TrocarSenha: (e) => {

            e.preventDefault();
            JSCore.Popup.Modal.Show('#ModalTrocarSenha', false);

        }
    };

    // Retorno de Objeto
    const _TrocarSenha = {};

    Me.Init();
    return _TrocarSenha;
}

JSCore.Pronto((JSCore, $) => {
    window.TrocarSenha = new TrocarSenhaControl(JSCore, $);
});
