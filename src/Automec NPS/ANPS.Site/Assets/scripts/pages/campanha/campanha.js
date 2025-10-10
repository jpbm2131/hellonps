
'use strict';
const CampanhaMTR = function (JSCore) {

    const Ret = JSCore.Pipeline;

    Ret.GatilhosAtualizados = (Ctx) => { Ret.Publicar('gatilhos_atualizados', Ctx); }

    return Ret;

}
const CampanhaControl = function (JSCore, $) {

    const _MTR = new CampanhaMTR(JSCore);
    //const _Templates = window.Templates.Campanha;

    //const _Token = JSCore.API.Token;

    const _Controles = {};

    const Me = {
        Init: () => {
            Me.BindEvents();
            Me.IniciarControles();

            _Controles.Dashboard.ExibirDashBoard();

        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();

            $('#BtnSimular').on('click', Me.AbrirSimulacao);
            $('.view-btn').on('click', Me.OnPreviewModeClick);

        },
        IniciarControles: () => {
            _Controles.Dashboard = new DashBoardControl(JSCore, $);
            _Controles.MdlDisparos = new MdlDisparoControl(JSCore, $);
            _Controles.Gatilhos = new MdlGatilhosControl(JSCore, $, _MTR);
        },
        AbrirSimulacao: (e) => {

            var ID = e.currentTarget.dataset.pesquisaId;

            JSCore.Popup.Modal.Show('#MdlSimulacao', true,
                () => {
                    $('#IFrameSimulacao')[0].src = `/nps/sim/${ID}`;
                });
        },
        OnPreviewModeClick: (e) => {

            if (e.currentTarget.dataset.iframeClass === '') {
                $('#IFrameSimulacao').removeClass('mobile');
            } else {
                $('#IFrameSimulacao').addClass('mobile');
            }

            $('.preview-sel').removeClass('preview-sel');
            $(e.currentTarget).addClass('preview-sel');

        },
        //CloseModalCallBack: (e) => {
        //
        //},
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'gatilhos_atualizados':
                    Me.OnGatilhosAtualizados(Ctx);
                    break;
            }
        },
        OnGatilhosAtualizados: (Ctx) => {
            $('#QuantTotalGatilhos').text(Ctx.QuantGatilhos);
        }
    };

    // Retorno de Objeto
    const _Campanha = {
        OnEvento: Me.OnEvento

    };

    _MTR.Acoplar(_Campanha);

    Me.Init();
    return _Campanha;
}

JSCore.Pronto((JSCore, $) => {
    window.Campanha = new CampanhaControl(JSCore, $);
});
