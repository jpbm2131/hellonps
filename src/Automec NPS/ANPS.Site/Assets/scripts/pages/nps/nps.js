
'use strict';
//const NPSMTR = function (JSCore) {

//    const Ret = JSCore.Pipeline;

//    Ret.Funcao1 = (Ctx) => { Ret.Publicar('evento1', Ctx); }
//    Ret.Funcao2 = (Ctx) => { Ret.Publicar('evento2', Ctx); }
//    //Outros Comandos Aqui

//    return Ret;

//}
const NPSControl = function (JSCore, $) {

    //const _MTR = new NPSMTR(JSCore);
    //const _Templates = window.Templates.NPS;

    //const _Token = JSCore.API.Token;

    const _NPSCode = $('body')[0].dataset.code;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();
            $('input').on('input', Me.OnInput);
            $('textarea').on('input', Me.OnInput);
            $('.num-opt').on('click', Me.OnOptClick);
            $('.star').on('click', Me.OnStarClick);

            $('.js-btn-nps-flow-go').on('click', Me.AvancarEtapa);
            $('.js-btn-nps-flow-prev').on('click', Me.RetrocederEtapa);
            $('.js-btn-nps-flow-fim').on('click', Me.ExibirFim);

        },
        OnInput: (e) => {

            Me.LockUnlocBtn(e.currentTarget, e.currentTarget.value.trim().length > 0);
        },
        AvancarEtapa: (e) => {

            const $Container = $(e.currentTarget).closest('.js-nps-etapa');

            Me.RegistrarResposta($Container);

            $('.js-nps-etapa').not('.active').css('display', 'none').removeClass('d-none');

            $Container.fadeOut(() => {
                $Container.next().addClass('active').fadeIn();
            });

        },
        RetrocederEtapa: (e) => {
            const $Container = $(e.currentTarget).closest('.js-nps-etapa');
            $('.js-nps-etapa').not('.active').css('display', 'none').removeClass('d-none');

            $Container.fadeOut(() => {
                $Container.prev().addClass('active').fadeIn();
            });
        },
        ExibirFim: (e) => {

            $('#EtapasWrap').fadeOut(() => {
                $('#Fim').fadeIn();
            });

        },
        OnOptClick: (e) => {

            const $El = $(e.currentTarget);
            const $Container = $($El).closest('.js-nps-etapa');

            if ($El.hasClass('active')) {
                $El.removeClass('active');
                Me.LockUnlocBtn(e.currentTarget, false);
                return;
            }

            $('.num-opt', $Container).not($El).removeClass('active');

            $El.toggleClass('active');

            Me.LockUnlocBtn(e.currentTarget, $El.hasClass('active'));

        },
        OnStarClick: (e) => {

            const $El = $(e.currentTarget);
            const $Container = $($El).closest('.js-nps-etapa');

            if ($El.hasClass('active')) {
                $El.removeClass('active');
                Me.LockUnlocBtn(e.currentTarget, false);
                return;
            }

            $('.star', $Container).not($El).removeClass('active');

            $El.toggleClass('active');

            Me.LockUnlocBtn(e.currentTarget, $El.hasClass('active'));

        },
        LockUnlocBtn: (RefElement, UnLock) => {

            const $Container = $(RefElement).closest('.js-nps-etapa');
            const $Btn = $('.js-btn-nps-flow-go', $Container);

            if (!$Btn[0].dataset.requerido) {
                $Btn.removeClass('disabled');
                return;
            }

            $Btn.toggleClass('disabled', !UnLock);

        },
        RegistrarResposta: ($EtapaContainer) => {

            const EtapaNum = $EtapaContainer[0].dataset.etapaNum;
            const EndPoint = JSCore.API.MapEndPoint(`/v1/nps/${window.nps}/resposta`);

            JSCore.API.PostJson(EndPoint,
                null,
                Me.ObterParametrosDaEtapa($EtapaContainer),
                () => {
                    return {
                        EtapaNum
                    }
                },
                (Sucesso, Dados, ExData) => {


                    if (!Sucesso) {
                        console.error('Falha salvando a resposta');
                        return;
                    }

                    //if (Dados.payload) Dados = Dados.payload;
                    console.log(`Etapa ${ExData.EtapaNum} registrada`);
                }
            );


        },
        ObterParametrosDaEtapa: ($EtapaContainer) => {

            const EtapaTipo = $EtapaContainer[0].dataset.etapaTipo;
            const EtapaNum = $EtapaContainer[0].dataset.etapaNum;

            const Ret = {
                EtapaNum
            };

            switch (EtapaTipo.toLowerCase()) {
                case 'data':
                case 'hora':
                case 'resposta curta':
                    Ret.valor = Me.ValueOuNull($('input', $EtapaContainer).val());
                    break;
                case 'resposta longa':
                    Ret.valor = Me.ValueOuNull($('textarea', $EtapaContainer).val());
                    break;
                case 'escolha única':
                case 'escolha unica':
                    Ret.valor = Me.ValueOuNull($('input[type="radio"]:checked', $EtapaContainer).val());
                    break;
                case 'multipla escolha':
                case 'múltipla escolha':
                    Ret.valor = Me.ValueOuNull(($('input[type="checkbox"]:checked', $EtapaContainer).get().map(X => X.value)).join(','));
                    break;
                case 'pontuação':
                case 'pontuacao':
                    Ret.valor = Me.ValueOuNull($('.num-opt.active', $EtapaContainer).text());
                    break;
                case 'classificação':
                case 'classificacao':
                    Ret.valor = Me.ValueOuNull($('.star.active', $EtapaContainer).attr('data-estrela-num'));
                    break;
                case 'imagem':
                case 'texto':
                    Ret.val = null;

            }

            return Ret;

        },
        ValueOuNull: (Val) => {
            if (!Val) return null;
            return (Val.trim().length === 0) ? null : Val;
        }
    };

    // Retorno de Objeto
    const _NPS = {
        //OnEvento: Me.OnEvento
    };


    Me.Init();
    return _NPS;
}

JSCore.Pronto((JSCore, $) => {
    window.NPS = new NPSControl(JSCore, $);
});
