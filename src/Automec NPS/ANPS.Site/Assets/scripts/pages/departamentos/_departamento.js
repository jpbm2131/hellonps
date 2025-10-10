'use strict';
const DepartamentoControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    const _Templates = window.Templates.Departamentos;
    const _Token = JSCore.API.Token;

    let _ModalAddDptoControl;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#cmbDepartamentos').on('change', Me.SelecionarDpto);

            $('#BtnAddDepartamento').on('click', Me.CriarDepartamento);
            $('#BtnEditarDepartamento').on('click', Me.EditarDpto);

        },
        AdicionarDepartamento: (Dpto) => {

            const $Combo = $('#cmbDepartamentos');

            const CurOpt = JSCore.Combos.ObterOptionSelecionado($Combo);
            const EhSelecaoVazia = (!CurOpt || !!CurOpt.dataset.nulloption);


            $Combo.append(`<option value="${Dpto.registroID}">${Dpto.nome}</value>`);

            if (EhSelecaoVazia) {
                JSCore.Combos.SelecionarPeloValue($Combo, Dpto.registroID);
                $Combo.trigger('change');
            } else {
                JSCore.Popup.Toast.Sucesso('O departamento foi corretamente cadastrado', 'Novo departamento');
            }


        },
        ConstruirDepartamentos: (Departamentos) => {
            //JSCore.Utils.NotImplemented();
        },
        SelecionarDpto: (e) => {

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/departamento/${e.currentTarget.value}`);

            JSCore.API.Get(EndPoint,

                _Token,

                () => {
                    return {
                        //Btn: e.currentTarget,
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),

                    }
                },
                (Sucesso, Dados, ExData) => {

                    //ExData.Btn.spin.stop();
                    //ExData.Locker.UnLock();

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    Me.ExibirUltimasCampanhas(Dados.ultimasCampanhas);
                    Me.ExibirUsuariosLivres(Dados.operadores.livres);
                    Me.ExibirOperadores(Dados.operadores.operadores);
                    Me.ExibirGestores(Dados.operadores.gestores);
                    $('#BtnEditarDepartamento').removeClass('disabled');

                });

        },
        ExibirUltimasCampanhas: (UltimasCampanhas) => {

            const Html = _Templates.UltimasCampanhas(UltimasCampanhas);
            $('#UltimasCampanhas').html(Html);

        },
        ExibirUsuariosLivres: (Livres) => {

            const Html = _Templates.UsuariosLivres(Livres);
            $('#OperadoresLivres').html(Html);

            $('#OperadoresLivres li a').on('click', Me.AdicionarUsuario);

        },
        ExibirOperadores: function (Operadores) {

            const Html = _Templates.Operadores(Operadores);
            $('#Operadores').html(Html);

            $('#Operadores li a').on('click', Me.RemoverUsuario);
        },
        ExibirGestores: function (Gestores) {

            const Html = _Templates.Gestores(Gestores);
            $('#Gestores').html(Html);

            $('#Gestores li a').on('click', Me.RemoverUsuario);
        },
        AdicionarUsuario: (e) => {

            const DptoID = $('#cmbDepartamentos').val();
            const UserID = e.currentTarget.dataset.id;
            const TipoAssociacao = e.currentTarget.dataset.tipo;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/departamento/${DptoID}/usuario/${UserID}/${TipoAssociacao}`);


            JSCore.API.PostJson(EndPoint,
                _Token,
                null,
                () => {
                    return {
                        Target: e.currentTarget,
                        EhGestor: TipoAssociacao.toLowerCase() === 'gestor'
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),

                    }
                },
                (Sucesso, Dados, ExData) => {

                    //ExData.Btn.spin.stop();
                    //ExData.Locker.UnLock();

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    Me.MoverAssociacao(ExData.Target, ExData.EhGestor);

                    if ($(ExData.Target).closest('ul').children().length === 1) {
                        $(ExData.Target).closest('ul').append(_Templates.UsuariosLivres());
                    }

                    $(ExData.Target).closest('li').remove();
                });

        },
        RemoverUsuario: (e) => {

            e.preventDefault();

            const DptoID = $('#cmbDepartamentos').val();
            const UserID = e.currentTarget.dataset.id;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/estrutural/departamento/${DptoID}/usuario/${UserID}`);

            JSCore.API.Delete(EndPoint,
                _Token,
                () => {
                    return {
                        Target: e.currentTarget
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),
                    }
                },
                (Sucesso, Dados, ExData) => {


                    //ExData.Locker.UnLock();

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    Me.AdicionarUserLivre(ExData.Target, ExData.EhGestor);


                    if ($(ExData.Target).closest('ul').children().length === 1) {
                        $(ExData.Target).closest('ul').append(_Templates.Gestores());
                    }

                    $(ExData.Target).closest('li').remove();

                });

        },
        MoverAssociacao: (ElementoRef, EhGestor) => {

            const Nome = $('.js-usr-nome', $(ElementoRef).closest('li')).text();
            const ID = ElementoRef.dataset.id;

            const Fact = EhGestor ? _Templates.Operadores : _Templates.Gestores;

            const $Html = $(Fact([{ nome: Nome, registroID: ID }])[0]);
            const $Cont = $(EhGestor ? '#Gestores' : '#Operadores');
            $Cont.children('.li-full').remove();

            $Cont.append($Html);

            $('a', $Html).on('click', Me.RemoverUsuario);



        },
        AdicionarUserLivre: (ElementoRef) => {


            const Nome = $('.js-usr-nome', $(ElementoRef).closest('li')).text();
            const ID = ElementoRef.dataset.id;

            const $Html = $(_Templates.UsuariosLivres([{ nome: Nome, registroID: ID }])[0]);
            const $Cont = $('#OperadoresLivres');
            $Cont.children('.li-full').remove();

            $Cont.append($Html);

            $('a', $Html).on('click', Me.AdicionarUsuario);

        },
        CriarDepartamento: () => {
            const CurrEstabelecimentoID = parseInt($('#cmbEstabelecimentos').val());

            const ModalControl = _ModalAddDptoControl ?? (_ModalAddDptoControl = new ModalDepartamentoControl(JSCore, $, MTR));
            ModalControl.IniciarCadastro(CurrEstabelecimentoID);
        },
        EditarDpto: () => {

            const Dpto = JSCore.Combos.ObterSelecao('#cmbDepartamentos');

            const ModalControl = _ModalAddDptoControl ?? (_ModalAddDptoControl = new ModalDepartamentoControl(JSCore, $, MTR));
            ModalControl.EditarDepartamento(Dpto.value, Dpto.text);

        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'departamento_adicionado':
                    //Operação
                    break;
            }
        },
    };

    // Retorno de Objeto
    const _Departamento = {
        //OnEvento: Me.OnEvento
        AdicionarDepartamento: Me.AdicionarDepartamento,
        CriarDepartamento: Me.CriarDepartamento
    };

    //MTR.Acoplar(_Departamento);	

    Me.Init();

    return _Departamento;
}
