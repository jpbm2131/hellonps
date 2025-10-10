'use strict';
const EtapaRespostaPontuacaoControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaPontuacao;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);

    let _Dados = DadosIniciais || {};
    const TEMPLATE = '#Tpl_Pontuacao';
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
                Me.BindEvents();
                MTR.BloquearControles();
                CallBack(_Dados);
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar()) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaPontuacao.EtapaInfo.tipo);

            _Dados.limites = {
                de: parseInt($('#CmbDe').val()),
                ate: parseInt($('#CmbAte').val())
            }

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

            JSCore.Combos.SelecionarPeloValue('#CmbDe', _Dados.limites.de);
            JSCore.Combos.SelecionarPeloValue('#CmbAte', _Dados.limites.ate);

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();

        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;

            _Dados.limites = _Dados.limites || { de: 1, ate: 5 };

            _Dados.instance = _EtapaRespostaPontuacao;
        },
        ObterJson: () => {
            return _Dados;
        }
    };

    // Retorno de Objeto
    const _EtapaRespostaPontuacao = {
        //OnEvento: Me.OnEvento
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson

    };

    Object.defineProperties(_EtapaRespostaPontuacao,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Pontuação',
                        icon: 'icon-pontuacao'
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

    //MTR.Acoplar(_EtapaRespostaPontuacao);	

    Me.Init();

    return _EtapaRespostaPontuacao;
}
