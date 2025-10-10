'use strict';
const EtapaRespostaLongaControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaLongaControl;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);

    let _Dados = DadosIniciais || {};
    const TEMPLATE = '#Tpl_TextoLongo';
    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

        },
        RenderIn: (Container, CallBack) => {

            Me.CarregarDadosIniciais();

            JSCore.Utils.TrocarTemplate('#Tpl_TextoLongo', Container, async () => {
                _MainCnt.IniciarEditor('#Editor').then(() => {
                    Me.BindEvents();
                    MTR.BloquearControles();
                    CallBack(_Dados);
                });
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar()) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaLonga.EtapaInfo.tipo);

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

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();

        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;

            _Dados.instance = _EtapaRespostaLonga;
        },
        ObterJson: () => {
            return _Dados;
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
    const _EtapaRespostaLonga = {
        //OnEvento: Me.OnEvento
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson
    };

    Object.defineProperties(_EtapaRespostaLonga,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Resposta Longa',
                        icon: 'icon-resposta-longa'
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

    //MTR.Acoplar(_EtapaRespostaLongaControl);	

    Me.Init();

    return _EtapaRespostaLonga;
}
