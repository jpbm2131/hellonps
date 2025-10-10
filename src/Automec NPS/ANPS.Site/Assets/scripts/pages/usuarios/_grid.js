'use strict';
const UserGridControl = function (JSCore, $, MTR, $table) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#GridOperadores>tbody>tr').on('click', Me.OnRowClick);
        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'iniciar_novo_cadastro':
                    Me.LockUnlockGrid(true);
                    $('#GridOperadores>tbody>tr').removeClass('active');
                    break;
                case 'estado_alterado':
                    Me.LockUnlockGrid(Ctx.valor === 0 || Ctx.valor === 1);
                    break;
                case 'usuario_cadastrado':
                    Me.AdicionarUsuario(Ctx);
                    break;
                case 'exibir_operador':
                    Me.SelecionarOperador(Ctx);
                    break;
                case 'usuario_alterado':
                    Me.AtualizarGrid(Ctx);
                    break;
            }
        },
        LockUnlockGrid: (Bloquear) => {
            $('#GridOperadores').toggleClass('bloqueado', Bloquear);
        },
        AdicionarUsuario: (Ctx) => {

            const CloneNode = $('#TmplOperadorGridRow')[0].content.cloneNode(true).children[0];
            const $Clone = $(CloneNode);

            CloneNode.dataset.id = Ctx.registroID;

            $('.js-nome', $Clone).text(Ctx.nome);
            $('.js-avatar', $Clone).addClass('avatar-' + Ctx.operador.classeDeAcesso.valor);
            $('.js-classe-acesso', $Clone).addClass('badge-ca-' + Ctx.operador.classeDeAcesso.valor).text(Ctx.operador.classeDeAcesso.tipo);


            let $Tbl = $('#GridOperadores>tbody');

            $Tbl.append(CloneNode);

            let Rows = $Tbl.find('tr').get();

            Rows.sort(function (a, b) {
                let A = $(a).find('td:eq(0)').text().trim().toLowerCase();
                let B = $(b).find('td:eq(0)').text().trim().toLowerCase();
                return A.localeCompare(B);
            });

            // recoloca em ordem
            $.each(Rows, (_, Row) => {
                $Tbl.append(Row);
            });
        },
        OnRowClick: (e) => {
            MTR.ExibirOperador({
                operadorID: parseInt(e.currentTarget.dataset.id)
            });
        },
        SelecionarOperador: (Ctx) => {

            $('#GridOperadores>tbody>tr').removeClass('active').filter(`[data-id="${Ctx.operadorID}"]`).addClass('active');

        },
        AtualizarGrid: (Operador) => {

            const $TR = $(`#GridOperadores>tbody>tr[data-id="${Operador.registroID}"]`);

            function RemoverClasses(El, ClsPrefixo) {
                El.classList.forEach(Cls => {
                    if (Cls.startsWith(ClsPrefixo)) {
                        El.classList.remove(Cls);
                    }
                });
            }

            RemoverClasses($('.js-avatar', $TR)[0], 'avatar-');
            RemoverClasses($('.js-classe-acesso', $TR)[0], 'badge-ca-');

            $('.js-nome', $TR).text(Operador.nome);
            $('.js-avatar', $TR).addClass(`avatar-${Operador.classeDeAcesso.valor}`);
            $('.js-classe-acesso', $TR).text(Operador.classeDeAcesso.tipo).addClass(`badge-ca-${Operador.classeDeAcesso.valor}`);


        }
    };

    // Retorno de Objeto
    const _UserGrid = {
        OnEvento: Me.OnEvento

    };

    MTR.Acoplar(_UserGrid);

    Me.Init();

    return _UserGrid;
}
