'use strict';
const EtapaRespostaHoraControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaHora;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);

    let _Dados = DadosIniciais || {};

    const TEMPLATE = '#Tpl_Hora';
    let _$Container;
    const Me = {
        Init: () => {

        },
        BindEvents: () => {

            $('.js-chkdtatual').on('change', Me.UseDtAtualChange);
            $('input', _$Container).on('change', MTR.BloquearControles);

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

            if (!_MainCnt.Validar(Me.Validar)) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaHora.EtapaInfo.tipo);


            _Dados.minHora = $('#HoraMin').val();
            _Dados.maxHora = $('#HoraMax').val();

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

            if (_Dados.minHora !== null) $('#HoraMin').val(_Dados.minHora);
            if (_Dados.maxHora !== null) $('#HoraMax').val(_Dados.maxHora);

            $('.js-chkdtatual').trigger('change');

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();


        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;

            _Dados.instance = _EtapaRespostaHora;

        },
        Validar: () => {

            let Ret = true;

            const $Hmn = $('#HoraMin');
            const $Hmx = $('#HoraMax');

            if ($Hmn.val() === '') {
                $Hmn.addClass('is-invalid');
                Ret = false;
            }

            if ($Hmx.val() === '') {
                $Hmx.addClass('is-invalid');
                Ret = false;
            }

            const MinHora = Me.ObterHoje();
            const MaxHora = Me.ObterHoje();

            const StMinHora = $Hmn.val().split(':');
            const StMaxHora = $Hmx.val().split(':');

            MinHora.setHours(parseInt(StMinHora[0]), parseInt(StMinHora[1]), 0, 0);
            MaxHora.setHours(parseInt(StMaxHora[0]), parseInt(StMaxHora[1]), 0, 0);

            if (MinHora >= MaxHora) {

                $Hmn.addClass('is-invalid');
                $Hmx.addClass('is-invalid');

                JSCore.Popup.Toast.Alerta('A hora mínima deve ser anterior a hora máxima');

                Ret = false;

            }

            return Ret;

        },
        ObterHoje: function () {
            const Dt = new Date();
            Dt.setHours(0, 0, 0, 0);
            return Dt;
        },
        ObterJson: () => {
            return _Dados;
        }

    };

    // Retorno de Objeto
    const _EtapaRespostaHora = {
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson

    };
    Object.defineProperties(_EtapaRespostaHora,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Hora',
                        icon: 'icon-hora'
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

    //MTR.Acoplar(_EtapaRespostaHora);	

    Me.Init();

    return _EtapaRespostaHora;
}
