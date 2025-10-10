'use strict';
const EtapaRespostaImagemControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaImagem;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);


    let _Dados = DadosIniciais || {};
    const TEMPLATE = '#Tpl_Imagem';
    let _$Container;

    const Me = {
        Init: () => {
        },
        BindEvents: () => {
            $('input', _$Container).on('change', MTR.BloquearControles);
            $('#Arquivo').on('change', Me.CarregarImagem);
        },
        RenderIn: (Container, CallBack) => {

            Me.CarregarDadosIniciais();

            JSCore.Utils.TrocarTemplate(TEMPLATE, Container, async () => {
                await _MainCnt.IniciarEditor('#Editor');
                Me.BindEvents();
                _$Container = $(TEMPLATE);
                MTR.BloquearControles();
                CallBack(_Dados);
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar(Me.ValidarInterno)) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaImagem.EtapaInfo.tipo);

            _Dados.Imagem = $('#ImgPreview').attr('src');

            MTR.SalvarEtapa(_Dados);

            _MainCnt.Desbloquear();

            return true;
        },
        Ativar: () => {
            _MainCnt.Ativar();
        },
        CarregarDados: async (DadosIniciais) => {

            Me.CarregarDadosIniciais(DadosIniciais);

            $('#EtapaTitulo').text(_Dados.titulo);

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();

        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;

            if (_Dados.imagem) {
                $('#ImgPreviewWrap').removeClass('d-none');
                $('#ImgPreview').attr('src', _Dados.imagem);
            }

            _Dados.instance = _EtapaRespostaImagem;
        },
        ValidarInterno: () => {

            let Ret = !$('#ImgPreviewWrap').hasClass('d-none');
            if (!Ret) $('#Arquivo').addClass('is-invalid');

            return Ret;
        },
        CarregarImagem: (e) => {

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
                $('#ImgPreview').attr('src', Base64String);
                $('#ImgPreviewWrap').removeClass('d-none');
            };

            const img = new Image();
            img.onload = function () {

                if (img.width > 1000 || img.height > 1000) {
                    e.preventDefault();
                    JSCore.Popup.Toast.Erro('A imagem deve ter altura e largura de no máximo 1000px');
                    e.currentTarget.value = '';
                    return;
                }

                Reader.readAsDataURL(File);
            };

            img.src = URL.createObjectURL(File);


        },
        ObterJson: () => {
            return _Dados;
        }
    };

    // Retorno de Objeto
    const _EtapaRespostaImagem = {
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson

    };

    Object.defineProperties(_EtapaRespostaImagem,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Imagem',
                        icon: 'icon-imagem'
                    }
                }
            },
            Bloqueada: {
                get: () => {
                    return _MainCnt.EhBloqueado;
                }
            },
            ID: {
                get: () => {
                    return _MainCnt.ID;
                }
            }
        });

    //MTR.Acoplar(_EtapaRespostaImagem);	

    Me.Init();

    return _EtapaRespostaImagem;
}
