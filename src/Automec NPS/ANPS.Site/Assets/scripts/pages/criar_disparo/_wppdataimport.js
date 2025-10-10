'use strict';
const WppDataImportControl = function (JSCore, $, MTR) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.WppDataImport;
    const _Token = JSCore.API.Token;

    const _Skeleton = {
        TemplatesData: null
    }

    const Me = {
        Init: () => {

            Me.IniciarSelect2();
            Me.BindEvents();


        },
        BindEvents: () => {

            $('#CmbTipoArquivoWpp').on('change', Me.OnTipoAlterado);
            $('#btnImportar').on('click', Me.IniciarImportacao);
            $('#ChkEnvioImediato').on('change', Me.EnvioImediatoChanged)[0]
                .dispatchEvent(new Event('change', { bubbles: true }));

        },
        OnTipoAlterado: (e) => {

            const Idx = e.currentTarget.selectedIndex;
            $('#WppImportWrap').toggleClass('d-none', e.currentTarget.selectedIndex === -1);

            if (Idx === -1) return;

            $('#WppArquivo')[0].accept = e.currentTarget.children[Idx].dataset.mime;

        },
        IniciarSelect2: () => {

            $('#CmbTemplatesWpp').select2({
                language: Select2BR(),
                placeholder: 'selecione'
            }).on('change', Me.PesquisaCmbChanged);
        },
        PesquisaCmbChanged: (e) => {

            if (e.currentTarget.value.length === 0) return;
            if (!_Skeleton.TemplatesData) _Skeleton.TemplatesData = JSON.parse($('#JsonTemplates').text());


            $('#TemplatePreview')
                .text(_Skeleton.TemplatesData
                    .find(X => X.GatewayTemplateID === e.currentTarget.value)
                    .DadosTemplate)
                .parent()
                .removeClass('d-none');

        },
        IniciarImportacao: (e) => {

            if (!Validador.Validar('#WPPVForm')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(`/v1/campanhas/whatsapp/disparos/analisar`);

            JSCore.API.PostBytes(EndPoint,
                _Token,
                Me.ObterParametrosAnalise(),
                () => {
                    return {
                        Btn: e.currentTarget,
                        Tipo: $('#CmbTipoArquivoWpp').val()

                    }
                },
                (Sucesso, Dados, ExData) => {

                    ExData.Btn.spin.stop();

                    if (!Sucesso) {
                        JSCore.Popup.Modal.Show('#ModalErroArquivoWPP', true, () => Me.ShowModalErro(Dados.title, ExData.Tipo));
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;
                    MTR.DisparoProcessado(Dados);
                });
        },
        EnvioImediatoChanged: (e) => {

            $('#TxtDataAgendamento, #TxtHoraAgendamento').attr('readonly', e.currentTarget.checked).val('');

            if (e.currentTarget.checked) {
                const Now = new Date();

                const Data = Now.toISOString().split('T')[0];
                const Hora = Now.toTimeString().slice(0, 5);

                document.getElementById('TxtDataAgendamento').value = Data;
                document.getElementById('TxtHoraAgendamento').value = Hora;
            } else {
                document.getElementById('TxtDataAgendamento').focus();
            }

        },
        ObterParametrosAnalise: () => {

            return {
                ArquivoDados: $('#WppArquivo')[0].files[0],
                TipoArquivo: $('#CmbTipoArquivoWpp').val(),
                TemplateID: $('#CmbTemplatesWpp').val()
            }
        },
        ShowModalErro: (Erro, Tipo) => {

            $('.js-erro-arquivowpp-titulo').text(Erro);
            const EhCsv = Tipo.toLowerCase() === 'csv';
            $('#ErroCsvInfo').toggleClass('d-none', !EhCsv);
            $('#ErroXlsInfo').toggleClass('d-none', EhCsv);

        },


        //OnEvento: (Evento, Ctx) => {
        //	switch(Evento.toLowerCase()){
        //		case 'nome_evento':	
        //			//Operação
        //			break;
        //	}
        //},
    };

    // Retorno de Objeto
    const _WppDataImport = {
        //OnEvento: Me.OnEvento

    };

    //MTR.Acoplar(_WppDataImport);	

    Me.Init();

    return _WppDataImport;
}
