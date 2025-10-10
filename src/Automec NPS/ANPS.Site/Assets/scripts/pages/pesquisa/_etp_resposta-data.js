'use strict';
const EtapaRespostaDataControl = function (JSCore, $, MTR, DadosIniciais = null) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaRespostaData;
    //const _Token = JSCore.API.Token;

    const _MainCnt = new EtapaBaseControl(JSCore, $, MTR, DadosIniciais);

    let _Dados = DadosIniciais || {};

    const TEMPLATE = '#Tpl_Data';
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

            JSCore.Utils.TrocarTemplate('#Tpl_Data', Container, async () => {
                await _MainCnt.IniciarEditor('#Editor');
                Me.BindEvents();
                _$Container = $(Container);
                MTR.BloquearControles();
                CallBack(_Dados);
            });

        },
        Salvar: () => {

            if (!_MainCnt.Validar(Me.Validar)) return false;

            _Dados = _MainCnt.ObterDadosBase(_EtapaRespostaData.EtapaInfo.tipo);

            const MinHj = $('#chkMinDataAtual').is(':checked');
            const MaxHj = $('#chkMaxDataAtual').is(':checked');

            const Hoje = Me.ObterHoje();

            _Dados.minData = {
                usarDataAtual: $('#chkMinDataAtual').is(':checked'),
                data: MinHj ? Hoje.toISOString() : (new Date($('#DtMin').val())).toISOString()
            };

            _Dados.maxData = {
                usarDataAtual: $('#chkMaxDataAtual').is(':checked'),
                data: MaxHj ? Hoje.toISOString() : (new Date($('#DtMax').val())).toISOString()
            };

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

            if (_Dados.minData.data && !_Dados.minData.usarDataAtual) $('#DtMin').val(_Dados.minData.data.substring(0, 10));
            if (_Dados.maxData.data && !_Dados.maxData.usarDataAtual) $('#DtMax').val(_Dados.maxData.data.substring(0, 10));

            $('#chkMinDataAtual').attr('checked', _Dados.minData.usarDataAtual);
            $('#chkMaxDataAtual').attr('checked', _Dados.maxData.usarDataAtual);

            $('.js-chkdtatual').trigger('change');

            await _MainCnt.DefinirConteudoCKEditor('#Editor', _Dados.descricao);
            _MainCnt.Desbloquear();


        },
        CarregarDadosIniciais: (DadosIniciais) => {

            _Dados = DadosIniciais || _Dados || {};

            _Dados.titulo = _Dados.titulo || 'Etapa';
            _Dados.descricao = _Dados.descricao || '';
            _Dados.requerida = _Dados.requerida ?? true;

            _Dados.minData = _Dados.minData || {
                usarDataAtual: false,
                data: null
            }

            _Dados.maxData = _Dados.maxData || {
                usarDataAtual: false,
                data: null
            }

            _Dados.instance = _EtapaRespostaData;

        },
        UseDtAtualChange: (e) => {

            const Sel = e.currentTarget.dataset.for;
            $(`#${Sel}`).parent().toggleClass('d-none', e.currentTarget.checked);

        },
        Validar: () => {

            let Ret = true;

            const MinHj = $('#chkMinDataAtual').is(':checked');
            const MaxHj = $('#chkMaxDataAtual').is(':checked');

            const Hoje = Me.ObterHoje();

            const strDtMin = $('#DtMin').val();
            const strDtMax = $('#DtMax').val();

            if (!MinHj && strDtMin.length === 0) {
                $('#DtMin').addClass('is-invalid');
                Ret = false;
            }

            if (!MaxHj && strDtMax.length === 0) {
                $('#DtMax').addClass('is-invalid');
                Ret = false;
            }

            if (!Ret) return Ret;

            const DtMin = MinHj ? Hoje : new Date((new Date(strDtMin)).setHours(0, 0, 0, 0));
            const DtMax = MaxHj ? Hoje : new Date((new Date(strDtMax)).setHours(0, 0, 0, 0));

            if (DtMax < DtMin) {

                $('#DtMax').addClass('is-invalid');
                $('#DtMax').addClass('is-invalid');

                JSCore.Popup.Toast.Alerta('A data mínima deve ser inferior a data máxima');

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
    const _EtapaRespostaData = {
        RenderIn: Me.RenderIn,
        Ativar: Me.Ativar,
        Salvar: Me.Salvar,
        CarregarDados: Me.CarregarDados,
        ObterJson: Me.ObterJson

    };




    Object.defineProperties(_EtapaRespostaData,
        {
            EtapaInfo: {
                get: () => {

                    return {
                        tipo: 'Data',
                        icon: 'icon-data'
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

    //MTR.Acoplar(_EtapaRespostaData);

    Me.Init();

    return _EtapaRespostaData;
}
