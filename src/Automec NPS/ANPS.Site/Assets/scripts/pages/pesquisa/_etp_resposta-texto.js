'use strict';
const EtapaRespostaTextoControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaTexto;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);


    let _Dados = DadosIniciais || {};
    const TEMPLATE = '#Tpl_Texto';

    const Me = {
        Init: () => {
        },
        BindEvents: () => {



        },
        RenderIn: (Container, CallBack) => {

            Me.CarregarDadosIniciais();

            JSCore.Utils.TrocarTemplate(TEMPLATE, Container, async () => {
                await _MainCnt.IniciarEditor('#Editor');
                MTR.BloquearControles();
                CallBack(_Dados);
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar()) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaTexto.EtapaInfo.tipo);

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

            _Dados.instance = _EtapaRespostaTexto;
        },
        ObterJson: () => {
            return _Dados;
        }
    };

    // Retorno de Objeto
    const _EtapaRespostaTexto = {
        //OnEvento: Me.OnEvento
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson

    };


    Object.defineProperties(_EtapaRespostaTexto,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Texto',
                        icon: 'icon-texto'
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

    //MTR.Acoplar(_EtapaRespostaTexto);

    Me.Init();

    return _EtapaRespostaTexto;
}


