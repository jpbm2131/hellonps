
'use strict';
const PesquisaMTR = function (JSCore) {

    const Ret = JSCore.Pipeline;

    Ret.BloquearControles = (Ctx) => { Ret.Publicar('controle_bloqueado', Ctx); }
    Ret.DesbloquearControles = (Ctx) => { Ret.Publicar('controle_desbloqueado', Ctx); }
    Ret.SalvarEtapa = (Ctx) => { Ret.Publicar('salvar_etapa', Ctx); }
    //Outros Comandos Aqui

    return Ret;

}
const PesquisaControl = function (JSCore, $) {

    const _MTR = new PesquisaMTR(JSCore);
    //const _Templates = window.Templates.Pesquisa;

    const _Token = JSCore.API.Token;

    const _Controles = {};

    const _Priv = {
        EhNovo: window.frontData.pesquisaID === 0,
        PesquisaID: window.frontData.pesquisaID
    }

    const Me = {
        Init: () => {
            Me.IniciarControles();
            Me.BindEvents();
            Me.CarregarEtapas();
        },
        BindEvents: () => {
            JSCore.Popup.Modal.AutoFocusOnOpen();

            $('#BtnCriarPesquisa').on('click', Me.CriarPesquisa);
            $('#PesquisaLogo').on('change', Me.CarregarImagem);
        },
        IniciarControles: () => {
            _Controles.Etapas = new EtapasControl(JSCore, $, _MTR);
        },
        CriarPesquisa: (e) => {

            if (_Controles.Etapas.QuantEtapas() === 0) {
                JSCore.Popup.Toast.Alerta('É necessário definir ao menos uma etapa', 'Sem etapas');
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            if (!Validador.Validar('#VForm')) {
                JSCore.Utils.LaddaStop(e.currentTarget);
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(_Priv.EhNovo ? `/v1/pesquisas/pesquisa` : `/v1/pesquisas/pesquisa/${_Priv.PesquisaID}`);
            const Metodo = _Priv.EhNovo ? JSCore.API.PostJson : JSCore.API.PutJson;

            Metodo(EndPoint,
                _Token,
                Me.ObterParametros(),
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

                    if (_Priv.EhNovo) {

                        $('#BtnCriarPesquisa').text('Alterar Pesquisa');
                        window.frontData.pesquisaID = Dados.pesquisaID;
                        _Priv.EhNovo = false;
                        _Priv.PesquisaID = Dados.pesquisaID;

                        JSCore.Popup.Toast.Sucesso('A pesquisa foi salva corretamente.', 'Pesquisa salva');
                        return;
                    }




                });

        },
        ObterParametros: () => {

            const Ret = {
                nome: $('#txtNome').val(),
                descricao: $('#txtDescricao').val(),
                ativa: $('#chkAtivo').is(':checked'),
                TextoRodape: $('#txtRodape').val(),
                JsonEtapas: _Controles.Etapas.ObterJson()
            }

            if ($('#LogoImg').attr('src').length > 0) {
                const ImgInfo = Me.ObterDadosImagem($('#LogoImg').attr('src'));
                Ret.LogoBase64 = ImgInfo.Base64;
                Ret.LogoMime = ImgInfo.MimeType;
            }

            return Ret;

        },
        ObterDadosImagem: (DataUrl) => {

            if (!DataUrl.startsWith('data:')) throw new Error('Formato inválido: não é uma data URL');


            const Partes = DataUrl.split(',');
            const Cabecalho = Partes[0];
            const Conteudo = Partes[1];

            const MimeType = Cabecalho.substring(5, Cabecalho.indexOf(';'));

            return {
                MimeType: MimeType,
                Base64: Conteudo
            };

        },
        CarregarImagem: () => {

            const File = event.target.files[0];
            if (!File) return;

            const MaxSize = .5 * 1024 * 1024; // 1MB

            if (File.size > MaxSize) {
                e.preventDefault();
                JSCore.Popup.Toast.Erro('O arquivo de imagem deve ter no máximo 500kb');
                e.currentTarget.value = '';
                return;
            }

            const Reader = new FileReader();

            Reader.onload = function (evt) {
                const Base64String = evt.target.result;
                $('#LogoImg').attr('src', Base64String);
                $('#ImgLogoWrap').removeClass('d-none');
            };

            const img = new Image();
            img.onload = function (e) {

                if (img.width > 300 || img.height > 300) {
                    e.preventDefault();
                    JSCore.Popup.Toast.Erro('A imagem deve ter altura e largura de no máximo 300px');
                    e.currentTarget.value = '';
                    return;
                }

                Reader.readAsDataURL(File);
            };

            img.src = URL.createObjectURL(File);
        },
        CarregarEtapas: () => {

            const $JData = $('#EtapasJData');
            var JData = $JData.html();

            if (JData.trim().length === 0) return;

            _Controles.Etapas.Carregar(JSON.parse(JData));
        }

        //CloseModalCallBack: (e) => {
        //
        //},
        //OnEvento: (Evento, Ctx) => {
        //	switch(Evento.toLowerCase()){
        //		case 'nome_evento':	
        //			//Operação
        //			break;
        //	}
        //},
    };

    // Retorno de Objeto
    const _Pesquisa = {
        //OnEvento: Me.OnEvento

    };


    //_MTR.Acoplar(_Pesquisa);

    Me.Init();
    return _Pesquisa;
}

JSCore.Pronto((JSCore, $) => {
    window.Pesquisa = new PesquisaControl(JSCore, $);
});
