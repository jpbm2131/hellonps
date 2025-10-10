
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

            $('.js-btn-nps-flow-prox').on('click', Me.AvancarEtapa);
            $('.js-btn-nps-flow-prev').on('click', Me.RetrocederEtapa);
            $('.js-btn-nps-flow-fim').on('click', Me.ExibirFim);

        },
        OnInput: (e) => {

            Me.LockUnlocBtn(e.currentTarget, e.currentTarget.value.trim().length > 0);
        },
        AvancarEtapa: (e) => {

            const $Container = $(e.currentTarget).closest('.js-nps-etapa');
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

            if (!$Btn[0].dataset.requerido) return;

            $Btn.toggleClass('disabled', !UnLock);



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
    const _NPS = {
        //OnEvento: Me.OnEvento

    };

    //Object.defineProperties(_NPS,
    //    {
    //        MTR: {
    //            get: () => {
    //                return _MTR;
    //            }
    //        }
    //    });

    //_MTR.Acoplar(_NPS);	

    Me.Init();
    return _NPS;
}

JSCore.Pronto((JSCore, $) => {
    window.NPS = new NPSControl(JSCore, $);
});
