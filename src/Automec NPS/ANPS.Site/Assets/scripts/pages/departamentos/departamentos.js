/* eslint-env es2021 */
'use strict';

const DeptosMTR = function (JSCore) {

    const Ret = JSCore.Pipeline;

    Ret.EstabelecimentoAdicionado = (Ctx) => { Ret.Publicar('estabelecimento_adicionado', Ctx); }
    Ret.DepartamentoAdicionado = (Ctx) => { Ret.Publicar('departamento_adicionado', Ctx); }

    return Ret;

}
const DeptosControl = function (JSCore, $) {

    const _MTR = new DeptosMTR(JSCore);
    //const _Templates = window.Templates.Deptos;

    const _Token = JSCore.API.Token;

    let _ModalEstabelecimentoControl;


    const _Controles = {};

    const Me = {
        Init: () => {
            Me.BindEvents();
            Me.IniciarControles();
        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();

            $('#BtnAddEstabelecimento').on('click', Me.AdicionarEstabelecimento);
            $('#BtnEditarEstabelecimento').on('click', Me.EditarEstabelecimento);

            $('#BtnAddPrimeiroDpto').on('click', Me.AdicionarPrimeiroDpto);
            $('#cmbEstabelecimentos').on('change', Me.OnEstabelecimentoAlterado);

        },
        IniciarControles: () => {

            _Controles.Departamento = new DepartamentoControl(JSCore, $, _MTR);

        },
        AdicionarPrimeiroDpto: () => {

            _Controles.Departamento.CriarDepartamento();

        },
        AdicionarEstabelecimento: () => {

            const ModalControl = _ModalEstabelecimentoControl ?? (_ModalEstabelecimentoControl = new ModalEstabelecimentoControl(JSCore, $, _MTR));
            ModalControl.IniciarCadastro();

        },
        EditarEstabelecimento: () => {

            const Estab = JSCore.Combos.ObterSelecao('#cmbEstabelecimentos');

            const ModalControl = _ModalEstabelecimentoControl ?? (_ModalEstabelecimentoControl = new ModalEstabelecimentoControl(JSCore, $, _MTR));
            ModalControl.EditarEstabelecimento(Estab.value, Estab.text);

        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'estabelecimento_adicionado':
                    Me.AdicionarEstabelecimentoNovo(Ctx);
                    break;
                case 'departamento_adicionado':
                    Me.ProcessarNovoDepartamento(Ctx);
                    break;
            }
        },
        AdicionarEstabelecimentoNovo: (Estabelecimento) => {

            const $Combo = $('#cmbEstabelecimentos');

            const CurOpt = JSCore.Combos.ObterOptionSelecionado($Combo);
            const EhSelecaoVazia = (!!CurOpt.dataset.nulloption);

            if (EhSelecaoVazia) {

                if (CurOpt.innerText.startsWith('Adicionar Novo')) {
                    JSCore.Combos.PreencherCombo($Combo, [{ value: Estabelecimento.registroID, text: Estabelecimento.nome }], true);
                    JSCore.Combos.SelecionarPeloValue($Combo, Estabelecimento.registroID);
                    $Combo.trigger('change');
                    return;
                }
            }


            $Combo.append(`<option value="${Estabelecimento.registroID}">${Estabelecimento.nome}</value>`);
            JSCore.Combos.Sort($Combo);

            if (EhSelecaoVazia) {
                JSCore.Combos.SelecionarPeloValue($Combo, Estabelecimento.registroID);
                $Combo.trigger('change');
            } else {
                JSCore.Popup.Toast.Sucesso('O estabelecimento foi corretamente cadastrado', 'Novo estabelecimento');
            }

        },
        OnEstabelecimentoAlterado: (e) => {

            Me.SetarBtnAlterarEstabelecimentoState(e);

            if (isNaN(e.currentTarget.value)) {
                Me.ShowHideMvSelecao(true);
                return;
            }

            const EstabelecimentoID = e.currentTarget.value;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/estabelecimento/${EstabelecimentoID}/departamentos`);

            JSCore.API.Get(EndPoint,
                _Token,
                () => {
                    return {
                        //Btn: e.currentTarget,
                        Locker: JSCore.Lock('.content-wrapper', 'Carregando...', true, 200),
                    }
                },
                (sucesso, dados, exData) => {

                    //exData.Btn.spin.stop();
                    exData.Locker.UnLock();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) dados = dados.payload;

                    if (dados.length === 0) {
                        Me.ExibirView('#MVMain_SemDpto');
                    } else {
                        Me.CarregarCombosDpto(dados);
                        Me.SelecionarDpto(dados[0].registroID);
                        Me.ExibirView('#MVMain_Dpto');
                    }

                });



        },
        ShowHideMvSelecao: (Show) => {

            if (!Show) {
                $('#MVMain_Selecao').addClass('d-none');
                return;
            }

            $('#MainMultiView .js-view').addClass('d-none');
            $('#MVMain_Selecao').removeClass('d-none');
        },
        ExibirView: (PainelID) => {

            $('#MainMultiView .js-view').addClass('d-none');
            $(PainelID).removeClass('d-none');

        },
        ProcessarNovoDepartamento: (Departamento) => {

            _Controles.Departamento.AdicionarDepartamento(Departamento);

            if (!$('#MVMain_SemDpto').is(':visible')) return;

            Me.ExibirView('#MVMain_Dpto');

        },
        SetarBtnAlterarEstabelecimentoState: (e) => {

            const Cnt = e?.currentTarget ?? $('#cmbEstabelecimentos');
            $('#BtnEditarEstabelecimento').toggleClass('disabled', isNaN(Cnt.value));
        },
        SelecionarDpto: () => {
            $('#cmbDepartamentos').trigger('change');
        },
        CarregarCombosDpto: (Dados) => {

            JSCore.Combos.PreencherCombo('#cmbDepartamentos', Dados.map(X => {
                return { text: X.nome, value: X.registroID };
            }), false);



        }

    };

    // Retorno de Objeto
    const _Deptos = {
        OnEvento: Me.OnEvento
    };

    Me.Init();

    _MTR.Acoplar(_Deptos);
    return _Deptos;
}

JSCore.Pronto((JSCore, $) => {
    window.Deptos = new DeptosControl(JSCore, $);
});
