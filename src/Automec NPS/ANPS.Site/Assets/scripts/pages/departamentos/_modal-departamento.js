'use strict';
const ModalDepartamentoControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.CTRL;
    const _Token = JSCore.API.Token;

    const _$ModalContainer = $('#ModalDepartamentoMgr');
    let _CurrEstabelecimentoID = 0;
    let _EdicaoInfo = null;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

            $('#BtnSalvarDepartamento').on('click', Me.SalvarDepartamento);

        },
        IniciarCadastro: (EstabelecimentoID) => {

            _CurrEstabelecimentoID = EstabelecimentoID;
            Me.ResetFormECamposModal();

            $('.js-titulo', _$ModalContainer).text('Cadastro de Departamento');
            JSCore.Popup.Modal.Show(_$ModalContainer, false);

        },
        ResetFormECamposModal: () => {

            $('#txtDepartamentoNome').val('');
            Validador.Limpar('#VFormDepartamento');

        },
        SalvarDepartamento: (e) => {

            if (!Validador.Validar('#VFormDepartamento')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            if (_EdicaoInfo) {
                Me.EditarAlterarDpto(e);
            } else {
                Me.AdicionarDpto(e);
            }

        },
        IniciarEdicaoDepartamento: (DepartamentoID, Nome) => {


            Me.ResetFormECamposModal();

            $('#txtDepartamentoNome').val(Nome);
            $('.js-titulo', _$ModalContainer).text('Edição de Departamento');

            _EdicaoInfo = {
                departamentoID: DepartamentoID,
                curNome: Nome
            }

            JSCore.Popup.Modal.Show(_$ModalContainer, false, null, () => { $('#txtDepartamentoNome')[0].select(); });
        },
        AdicionarDpto: (e) => {

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/estabelecimento/${_CurrEstabelecimentoID}/departamento`);

            JSCore.API.PostForm(EndPoint,
                _Token,
                {
                    nome: $('#txtDepartamentoNome').val()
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

                    JSCore.Popup.Modal.ObterModal('#ModalDepartamentoMgr').Close();

                    MTR.DepartamentoAdicionado(Dados);


                });

        },
        EditarAlterarDpto: (e) => {

            var EstabelecimentoID = JSCore.Combos.ObterSelecao('#cmbEstabelecimentos').value;
            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/estabelecimento/${EstabelecimentoID}/departamento/${_EdicaoInfo.departamentoID}`);

            JSCore.API.PutForm(EndPoint,
                _Token,
                {
                    nome: $('#txtDepartamentoNome').val()
                },
                () => {
                    return {
                        Btn: e.currentTarget,
                        Nome: $('#txtDepartamentoNome').val()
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

                    const Cmb = $('#cmbDepartamentos');
                    const Opt = Array.from(Cmb[0].options).find(X => X.value === _EdicaoInfo.departamentoID.toString());
                    Opt.innerText = exData.Nome;

                    JSCore.Popup.Modal.ObterModal('#ModalDepartamentoMgr').Close();

                });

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
        EditarDepartamento: Me.IniciarEdicaoDepartamento
    };

    //MTR.Acoplar(_CTRL);	

    Me.Init();

    return _CTRL;
}
