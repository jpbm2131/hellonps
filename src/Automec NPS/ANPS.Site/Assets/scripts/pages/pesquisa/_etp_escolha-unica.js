'use strict';
const EtapaEscolhaUnicaControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaEscolhaUnica;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);

    let _Dados = DadosIniciais || {};
    const TEMPLATE = '#Tpl_EscolhaUnica';

    const Me = {
        Init: () => {

        },
        BindEvents: () => {

            $('#OptContainer .lnk-del').on('click', Me.ExcluirOption);
            $('#OptContainer label').on('keydown', Me.OptKeyDown);
            $('#AddOpt').on('click', () => { Me.AddOption('Nova opção') });

        },
        RenderIn: (Container, CallBack) => {

            Me.CarregarDadosIniciais();

            JSCore.Utils.TrocarTemplate(TEMPLATE, Container, async () => {
                await _MainCnt.IniciarEditor('#Editor');
                Me.BindEvents();
                MTR.BloquearControles();
                CallBack(_Dados);
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar()) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaEscolhaUnica.EtapaInfo.tipo);

            _Dados.Opcoes = Me.ObterOpcoes();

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
            $('#chkRequerido').attr('checked', _Dados.requerida);

            Me.DefinirOptions(_Dados);

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();

        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;
            _Dados.opcoes = _Dados.opcoes ?? ['Opção 1', 'Opção 2'];
            _Dados.instance = _EtapaEscolhaUnica;
        },
        OptKeyDown: (e) => {

            if (e.keyCode === 13) {
                e.preventDefault();
                e.currentTarget.dataset.currentVal = e.currentTarget.innerText;
                e.currentTarget.blur();
            }

            MTR.BloquearControles();
        },
        AddOption: (Valor) => {

            const $Tpl = $($('#OptContainer').children().first()[0].outerHTML);
            $('label', $Tpl).text(Valor);


            $('#OptContainer').append($Tpl);

            const Qnt = $('.js-opt-line').length;

            $('.js-opt-line').toggleClass('del-nao-permitido', Qnt === 2);

            $('.icon-delete', $Tpl).parent().on('click', Me.ExcluirOption);
            $('label', $Tpl).on('keydown', Me.OptKeyDown);

            MTR.BloquearControles();
        },
        ExcluirOption: (e) => {

            $(e.currentTarget).closest('.js-opt-line').remove();
            const Qnt = $('.js-opt-line').length;
            $('.js-opt-line').toggleClass('del-nao-permitido', Qnt === 2);
            MTR.BloquearControles();
        },
        ObterOpcoes: () => {
            return $('#OptContainer label').get().map((o) => o.innerText);
        },
        DefinirOptions: (Dados) => {

            let QntIdx = 0;

            $('.js-opt-line').each((i, o) => {

                const $o = $(o);

                $('.icon-delete', $o).parent().on('click', Me.ExcluirOption);
                $('label', $o).text(Dados.opcoes[i]).on('keydown', Me.OptKeyDown);

                QntIdx++;
            });

            if (Dados.opcoes.length > QntIdx) {
                const Restante = Dados.opcoes.slice(QntIdx);
                Restante.forEach((o) => { Me.AddOption(o) });
            }
        },
        ObterJson: () => {
            return _Dados;
        }
    };

    // Retorno de Objeto
    const _EtapaEscolhaUnica = {
        //OnEvento: Me.OnEvento,
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson

    };

    Object.defineProperties(_EtapaEscolhaUnica,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Escolha Única',
                        icon: 'icon-escolha-unica'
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

    //MTR.Acoplar(_EtapaEscolhaUnica);	

    Me.Init();

    return _EtapaEscolhaUnica;
}
