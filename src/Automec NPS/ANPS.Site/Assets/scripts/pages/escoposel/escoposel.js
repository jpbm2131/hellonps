const EscopoSelControl = function (JSCore, $, AutoInit = true) {


    const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#BtnSelecionar').on('click', Me.SelecionarFranquia);
        },
        SelecionarFranquia: (e) => {

            if (!Validador.Validar('form')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            const ClienteID = JSCore.Combos.ObterSelecao('#cmbClientes').value;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/auth/sessao/cliente/`);

            JSCore.API.PostForm(EndPoint,
                _Token,
                {
                    clienteid: ClienteID
                },
                () => {
                    return {
                        Btn: e.currentTarget,
                        //Locker = JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),
                    }
                },
                (sucesso, dados, exData) => {

                    exData.Btn.spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) dados = dados.payload;

                    JSCore.API.StoreToken(dados.token, dados.expiracao);
                    window.location.href = '/';


                });

        }
    };

    // Retorno de Objeto

    const _EscopoSel = {
        Init: Me.Init,
    };


    if (AutoInit) Me.Init();

    return _EscopoSel;
}

JSCore.Pronto((JSCore, $) => {
    window.EscopoSel = new EscopoSelControl(JSCore, $);
});