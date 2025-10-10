'use strict';
const ModalEstabelecimentoControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.CTRL;
    const _Token = JSCore.API.Token;

    const _$ModalContainer = $('#ModalEstabelecimentoMgr');
    let _EdicaoInfo = null;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

            $('#BtnSalvarEstabelecimento').on('click', Me.SalvarEstabelecimento);

        },
        IniciarCadastro: () => {

            Me.ResetFormECamposModal();

            $('.js-titulo', _$ModalContainer).text('Cadastro de Estabelecimento');
            JSCore.Popup.Modal.Show(_$ModalContainer, false);

        },
        ResetFormECamposModal: () => {

            $('#txtEstabelecimentoNome').val('');
            Validador.Limpar('#VFormEstabelecimento');

        },
        SalvarEstabelecimento: (e) => {

            if (!Validador.Validar('#VFormEstabelecimento')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }


            if (_EdicaoInfo) {
                Me.EditarEstabelecimento(e);
            } else {
                Me.AdicionarEstabelecimento(e);
            }

        },
        AdicionarEstabelecimento: (e) => {


            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/estabelecimento`);

            JSCore.API.PostForm(EndPoint,
                _Token,
                {
                    nome: $('#txtEstabelecimentoNome').val()
                },
                () => {
                    return {
                        Btn: e.currentTarget
                        //Locker = JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),

                    }
                },
                (Sucesso, Dados, ExData) => {

                    ExData.Btn.spin.stop();
                    //exData.Locker.UnLock();

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    JSCore.Popup.Modal.ObterModal('#ModalEstabelecimentoMgr').Close();

                    MTR.EstabelecimentoAdicionado(Dados);


                });

        },
        EditarEstabelecimento: (e) => {

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/estabelecimento/${_EdicaoInfo.estabelecimentoID}`);

            JSCore.API.PutForm(EndPoint,
                _Token,
                {
                    nome: $('#txtEstabelecimentoNome').val()
                },
                () => {
                    return {
                        Btn: e.currentTarget,
                        Nome: $('#txtEstabelecimentoNome').val()
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),

                    }
                },
                (sucesso, dados, exData) => {

                    exData.Btn.spin.stop();
                    //exData.Locker.UnLock();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) dados = dados.payload;

                    const Cmb = $('#cmbEstabelecimentos');
                    const Opt = Array.from(Cmb[0].options).find(X => X.value === _EdicaoInfo.estabelecimentoID.toString());
                    Opt.innerText = exData.Nome;

                    JSCore.Popup.Modal.ObterModal('#ModalEstabelecimentoMgr').Close();

                });

        },
        IniciarEdicao: (EstabelecimentoID, Nome) => {

            Me.ResetFormECamposModal();

            $('#txtEstabelecimentoNome').val(Nome);
            $('.js-titulo', _$ModalContainer).text('Edição de Estabelecimento');

            _EdicaoInfo = {
                estabelecimentoID: EstabelecimentoID,
                curNome: Nome
            }

            JSCore.Popup.Modal.Show(_$ModalContainer, false, null, () => { $('#txtEstabelecimentoNome')[0].select(); });

        }
        //OnEvento: (Evento, Ctx) => {
        //	switch(Evento.toLowerCase()){
        //		case 'nome_evento':	
        //			//Operação
        //			break;
        //	}
        //},
    };

    // Retorno de Objeto
    const _CTRL = {
        //OnEvento: Me.OnEvento
        IniciarCadastro: Me.IniciarCadastro,
        EditarEstabelecimento: Me.IniciarEdicao
    };

    //MTR.Acoplar(_CTRL);	

    Me.Init();

    return _CTRL;
}
