'use strict';
const MdlDisparoControl = function (JSCore, $) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.MdlDisparos;
    const _Token = JSCore.API.Token;
    let _CurrentModalID = 0;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#TblDisparos tbody>tr').on('click', Me.AbrirModalDisparo);
            $('#TblEnvio tbody>tr>a').on('click', Me.OnActionClick);
            $('#PaginaMax').on('click', (e) => { e.preventDefault(); Me.Paginar(e.currentTarget.innerText) });
            $('#PageDown').on('click', (e) => { e.preventDefault(); Me.Paginar(e.currentTarget.parentElement.dataset.pagina) });
            $('#PageUp').on('click', (e) => { e.preventDefault(); Me.Paginar(e.currentTarget.parentElement.dataset.pagina) });
            $('#PaginadorFld').on('keyup', Me.GotoPage);
        },
        AbrirModalDisparo: (e) => {

            const ID = e.currentTarget.dataset.disparoId;
            _CurrentModalID = ID;

            JSCore.Popup.Modal.Show('#MldDisparo', false, () => {
                Me.CarregarDisparo(ID, 1);
            });

        },
        CarregarDisparo: (DisparoID, Pagina) => {

            if ($('#TblEnvios')[0].dataset.fullData) return;

            const EndPoint = JSCore.API.MapEndPoint(`/v1/campanhas/whatsapp/disparo/${DisparoID}?Pagina=${Pagina}`);

            JSCore.API.Get(EndPoint,
                _Token,
                null,
                (Sucesso, Dados, ExData) => {

                    if (!Sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;

                    const $Tbl = $('#TblEnvios');

                    if (Dados.length === 0) {
                        $Tbl[0].dataset.fullData = 'true';
                        return;
                    }

                    delete $Tbl[0].dataset.fullData;
                    $Tbl[0].dataset.pagina = Dados.paginacao.pagina;
                    Me.ExibirDadosNaTabela(Dados.envios);
                    Me.ExibirPaginador(Dados.paginacao);
                }
            );

        },
        ExibirPaginador: (Paginacao) => {

            if (Paginacao.paginas <= 1) {
                $('#Paginador').hide();
                return;
            }

            $('#PageDown').parent().toggleClass('disabled', Paginacao.pagina <= 1)[0].dataset.pagina = Paginacao.pagina - 1;
            $('#PageUp').parent().toggleClass('disabled', Paginacao.pagina >= Paginacao.paginas)[0].dataset.pagina = Paginacao.pagina + 1;

            $('#Paginador').show();
            $('#PaginadorFld').val(Paginacao.pagina);
            $('#PaginaMax').text(Paginacao.paginas);

        },
        ExibirDadosNaTabela: (Envios) => {

            const Tmpl = $('#RowEnvio')[0];
            const $TBody = $('#TblEnvios tbody');

            if ($TBody.hasClass('js-data-loading')) $TBody.html('');

            const Rows = Envios.map(Envio => {

                const $Row = $(Tmpl.content.cloneNode(true).children[0]);
                $Row[0].dataset.envioId = Envio.registroID;

                const DtDisparo = Envio.disparadoEm ? JSCore.Utils.ToDate(Envio.disparadoEm, true, false) : '<span class="text-center d-block w-100">-</span>';
                const DtUltima = Envio.ultimaAbertura ? JSCore.Utils.ToDate(Envio.ultimaAbertura, true, false) : '<span class="text-center d-block w-100">-</span>';
                const DtFim = Envio.concluidoEm ? JSCore.Utils.ToDate(Envio.concluidoEm, true, false) : '<span class="text-center d-block w-100">-</span>';

                $('.js-disp-dest', $Row).text(Envio.destino);
                $('.js-disp-dtdisp', $Row).html(DtDisparo);
                $('.js-disp-status .badge', $Row).text(Envio.status.tipo).addClass(`badge-envio-st-${Envio.status.valor}`);
                $('.js-disp-dtultima', $Row).html(DtUltima);
                $('.js-disp-dtfim', $Row).html(DtFim);

                $('.js-disp-link', $Row)[0].dataset.link = Envio.shareLink;
                $('.js-disp-view', $Row).toggleClass('disabled', !(Envio.status.valor === 3 || Envio.status.valor === 4));

                return $Row[0];

            });

            $('a', Rows).on('click', Me.OnActionClick);
            $TBody.append(Rows);

        },
        OnActionClick: (e) => {

            e.preventDefault();

            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'link':
                    navigator.clipboard.writeText(e.currentTarget.dataset.link)
                        .then(() => JSCore.Popup.Toast.Info('Link copiado para a memória'))
                        .catch(_ => JSCore.Popup.Toast.Info('Não foi possível copiar o link para a memória'));
                    break;
                case 'view':
                    JSCore.Popup.Modal.Show('#MdlResposta', false, () => {

                        const ID = $(e.currentTarget).closest('tr')[0].dataset.envioId;
                        $('#IframeReport')[0].src = `/nps/report/${ID}`;;

                    });
                    break;
            }

        },
        Paginar: (Pagina) => {

            const ID = _CurrentModalID;
            Me.CarregarDisparo(ID, Pagina);
        },
        GotoPage: (e) => {

            if (e.keyCode !== 13) return;
            if (!/^\d(\d{1,})?$/.test(e.currentTarget.value)) return;

            let Pagina = parseInt(e.currentTarget.value);
            if (Pagina > parseInt($('#PaginaMax').text())) {
                e.currentTarget.value = $('#PaginaMax').text();
                Pagina = e.currentTarget.value;
            }

            if (Pagina < 1) Pagina = 1;

            const ID = _CurrentModalID;
            Me.CarregarDisparo(ID, Pagina);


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
    const _MdlDisparos = {
        //OnEvento: Me.OnEvento

    };

    //MTR.Acoplar(_MdlDisparos);	

    Me.Init();

    return _MdlDisparos;
}
