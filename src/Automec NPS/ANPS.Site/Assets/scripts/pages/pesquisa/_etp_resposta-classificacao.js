'use strict';
const EtapaRespostaClassificacaoControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaClassificacao;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);

    let _Dados = DadosIniciais || {};
    const TEMPLATE = '#Tpl_Classificacao';
    let _$Container;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('select', _$Container).on('change', MTR.BloquearControles);

        },
        RenderIn: (Container, CallBack) => {

            Me.CarregarDadosIniciais();

            JSCore.Utils.TrocarTemplate(TEMPLATE, Container, async () => {
                await _MainCnt.IniciarEditor('#Editor');
                _$Container = $(Container);
                MTR.BloquearControles();
                CallBack(_Dados);
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar()) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaClassificacao.EtapaInfo.tipo);

            _Dados.Estrelas = parseInt($('#CmbEstrelas').val());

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

            JSCore.Combos.SelecionarPeloValue('#CmbEstrelas', _Dados.estrelas);

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();

        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;

            _Dados.instance = _EtapaRespostaClassificacao;
        },
        ObterJson: () => {
            return _Dados;
        }
    };

    // Retorno de Objeto
    const _EtapaRespostaClassificacao = {
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson
    };

    //MTR.Acoplar(_EtapaRespostaClassificacao);

    Object.defineProperties(_EtapaRespostaClassificacao,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Classificação',
                        icon: 'icon-classificacao'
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

    Me.Init();

    return _EtapaRespostaClassificacao;
}
