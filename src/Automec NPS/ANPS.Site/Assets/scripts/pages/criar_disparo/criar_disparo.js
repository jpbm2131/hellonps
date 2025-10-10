
'use strict';
const CriarDisparoMTR = function (JSCore) {

    const Ret = JSCore.Pipeline;

    Ret.DisparoProcessado = (Ctx) => { Ret.Publicar('disparo_processado', Ctx); }
    Ret.Funcao2 = (Ctx) => { Ret.Publicar('evento2', Ctx); }
    //Outros Comandos Aqui

    return Ret;

}
const CriarDisparoControl = function (JSCore, $) {

    const _MTR = new CriarDisparoMTR(JSCore);
    //const _Templates = window.Templates.CriarDisparo;
    const _Token = JSCore.API.Token;

    const _Priv = {};

    const _Controles = {};

    const Me = {
        Init: () => {
            Me.IniciarControles();
            Me.BindEvents();
        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();

            $('#LnkRefazer').on('click', Me.CancelarResumo);
            $('#LnkDownloadLinhasValidas').on('click', () => { Me.EfetuarDownloadLinhas(true) });
            $('#LnkDownloadLinhasInvalidas').on('click', () => { Me.EfetuarDownloadLinhas(false) });

            $('#BtnProcessarDisparos').on('click', Me.ProcessarDisparos);
            $('#BtnAtualizarTemplates').on('click', Me.AtualizarTemplates);
        },
        IniciarControles: () => {
            _Controles.WppDataImport = new WppDataImportControl(JSCore, $, _MTR);
        },
        //CloseModalCallBack: (e) => {
        //
        //},
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'disparo_processado':
                    Me.OnDisparoProcessado(Ctx);
                    break;
            }
        },
        OnDisparoProcessado: (ResumoDisparo) => {

            _Priv.CurrLinhasInvalidas = ResumoDisparo.linhasInvalidas;
            _Priv.CurrLinhasValidas = ResumoDisparo.linhasValidas;

            $('#QuantLinhasValidas').text(ResumoDisparo.quantValidas);
            $('#QuantLinhasInvalidas').text(ResumoDisparo.quantInvalidas);
            $('#QuantLinhasVazias').text(ResumoDisparo.quantVazias);

            $('#LnkDownloadLinhasInvalidas').toggleClass('disabled', (_Priv.CurrLinhasInvalidas.length === 0));

            $('#NomeArquivo').text($('#WppArquivo')[0].files[0].name);
            $('#Agendamento').text(Me.CalcularAgendamento());
            $('#NomeTemplate').text($('#CmbTemplatesWpp').text());

            Me.TrocarPainel('#MVMain_ResumoDisparo');

        },
        CancelarResumo: (e) => {

            e.preventDefault();
            Me.TrocarPainel('#MVMain_ImportarTabela');
        },
        TrocarPainel: (PainelID) => {

            const $Painel = $(PainelID);
            $('.js-view', $Painel.parent()).addClass('d-none');
            $Painel.removeClass('d-none');
        },
        BaixarCsv: (Linhas, NomeArquivo) => {

            if (!Linhas) return;

            const Conteudo = Linhas.join('\r\n');
            const BOM = '\uFEFF'; // BOM melhora abertura no Excel pt-BR (UTF-8);
            const BlobObj = new Blob([BOM + Conteudo], { type: 'text/csv;charset=utf-8' });

            const Url = URL.createObjectURL(BlobObj);
            const A = document.createElement('a');
            A.href = Url;
            A.download = NomeArquivo;
            document.body.appendChild(A);
            A.click();
            A.remove();
            URL.revokeObjectURL(Url);
        },
        EfetuarDownloadLinhas: (Validas) => {
            Me.BaixarCsv(Validas ? _Priv.CurrLinhasValidas : _Priv.CurrLinhasInvalidas, `Disparos ${(Validas ? 'Válidos' : 'Inválidos')}.csv`);
        },
        CalcularAgendamento: () => {

            if ($('#ChkEnvioImediato').is(':checked')) return 'Imediato';

            const DataStr = $('#TxtDataAgendamento').val();
            const HoraStr = $('#TxtHoraAgendamento').val();

            if (!DataStr || !HoraStr) return "";
            const [Ano, Mes, Dia] = DataStr.split("-").map(Number);
            const [Hora, Min] = HoraStr.split(":").map(Number);
            const Pad = N => String(N).padStart(2, "0");
            return `${Pad(Dia)}/${Pad(Mes)}/${Ano} ${Pad(Hora)}:${Pad(Min)}`;
        },
        ProcessarDisparos: (e) => {

            const EndPoint = JSCore.API.MapEndPoint(`/v1/campanhas/whatsapp/disparos`);

            JSCore.API.PostJson(EndPoint,
                _Token,
                Me.ObterDadosDoDisparo(),
                () => {

                    $('#LnkRefazer').addClass('disabled');

                    return {
                        Btn: e.currentTarget,
                        //Locker: JSCore.Lock(Seletor,Mensagem,Horizontal,IconSz,Options),
                    }
                },
                (Sucesso, Dados, ExData) => {

                    //ExData.Locker.UnLock();

                    if (!Sucesso) {

                        ExData.Btn.spin.stop();
                        $('#LnkRefazer').removeClass('disabled');
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(Dados), 'Erro Ocorrido');
                        return;
                    }

                    if (Dados.payload) Dados = Dados.payload;
                    JSCore.Popup.AlertAsync('Os disparos foram criados corretamente e serão envados conforme a diretiva de agendamento especificada.', 'Disparos criados!').then(
                        () => {
                            const CampanhaID = $('#HdlfCampanhaID').val();
                            window.location.href = `/campanha/${CampanhaID}`;
                        }
                    );

                });

        },
        ObterDadosDoDisparo: () => {

            let Agendamento = Me.AgoraISO();

            if (!$('#ChkEnvioImediato').is(':checked')) {


                const DataStr = $('#TxtDataAgendamento').val();
                const HoraStr = $('#TxtHoraAgendamento').val();

                const [Y, M, D] = DataStr.split("-").map(Number);
                const [H, N = 0, S = 0] = HoraStr.split(":").map(Number);

                const Pad = n => String(n).padStart(2, "0");
                Agendamento = `${Y}-${Pad(M)}-${Pad(D)}T${Pad(H)}:${Pad(N)}:${Pad(S)}`;

            }

            return {
                Disparos: _Priv.CurrLinhasValidas,
                Agendamento,
                CampanhaID: parseInt($('#HdlfCampanhaID').val()),
                TemplateID: $('#CmbTemplatesWpp').val()
            }
        },
        AgoraISO: () => {

            const Data = new Date();                 // hora do computador
            const Pad = N => String(N).padStart(2, '0');
            const OffMin = -Data.getTimezoneOffset(); // ex: -180 no Brasil
            const Sign = OffMin >= 0 ? '+' : '-';
            const Oh = Pad(Math.floor(Math.abs(OffMin) / 60));
            const Om = Pad(Math.abs(OffMin) % 60);

            return `${Data.getFullYear()}-${Pad(Data.getMonth() + 1)}-${Pad(Data.getDate())}` +
                `T${Pad(Data.getHours())}:${Pad(Data.getMinutes())}:${Pad(Data.getSeconds())}` +
                `${Sign}${Oh}:${Om}`;           // ex: 2025-09-20T14:05:00-03:00
        },
        AtualizarTemplates: () => {

            window.location.href = window.location.pathname + '?c=' + JSCore.Utils.ObterQueryString().c + '&u=1';

        }

    };

    // Retorno de Objeto
    const _CriarDisparo = {
        OnEvento: Me.OnEvento

    };

    _MTR.Acoplar(_CriarDisparo);

    Me.Init();
    return _CriarDisparo;
}

JSCore.Pronto((JSCore, $) => {
    window.CriarDisparo = new CriarDisparoControl(JSCore, $);
});
