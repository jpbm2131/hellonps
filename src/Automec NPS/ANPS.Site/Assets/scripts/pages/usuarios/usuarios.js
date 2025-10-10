
'use strict';
const UsuarioMTR = function (JSCore) {

    const Ret = JSCore.Pipeline;

    Ret.IniciarNovoCadastro = (Ctx) => { Ret.Publicar('iniciar_novo_cadastro', Ctx); }
    Ret.UsuarioCadastrado = (Ctx) => { Ret.Publicar('usuario_cadastrado', Ctx); }
    Ret.UsuarioAlterado = (Ctx) => { Ret.Publicar('usuario_alterado', Ctx); }
    Ret.EstadoAlterado = (Ctx) => { Ret.Publicar('estado_alterado', Ctx); }
    Ret.ExibirOperador = (Ctx) => { Ret.Publicar('exibir_operador', Ctx); }

    return Ret;

}
const UsuarioControl = function (JSCore, $) {

    const _MTR = new UsuarioMTR(JSCore);

    const _Token = JSCore.API.Token;

    const _Controles = {};

    const _Priv = {
        CurrentState: null
    };

    const Me = {
        Init: () => {

            Me.IniciarControles();
            Me.BindEvents();
        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();
            $('#BtnNovo').on('click', Me.OnBtnNovoClick);

        },
        IniciarControles: () => {
            _Controles.Grid = new UserGridControl(JSCore, $, _MTR);
            _Controles.Form = new UserFormControl(JSCore, $, _MTR);
        },
        OnBtnNovoClick: (e) => {

            $(e.currentTarget).addClass('disabled');
            _MTR.IniciarNovoCadastro();

        },
        ExibirView: (MvMain, View) => {

            const $Main = $(MvMain);
            const $Active = $('.js-view.active', $Main);
            $Active.fadeOut(() => {
                $Active.removeClass('active');
                $(View).addClass('active').fadeIn();
            });

        },
        //CloseModalCallBack: (e) => {
        //
        //},
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'estado_alterado':
                    Me.OnEstadoAlterado(Ctx);
                    //Operação
                    break;
            }
        },
        OnEstadoAlterado: (Estado) => {

            switch (Estado.valor) {
                case 0: // CADASTRO
                    $('#BtnNovo').addClass('disabled');
                    if (!_Priv.CurrentState || _Priv.CurrentState.valor === 2) Me.ExibirView('#MVMain', '#MView_Form');
                    break;
                case 1: //EDICAO
                    $('#BtnNovo').addClass('disabled');
                    break;
                case 2: //IDLE
                    $('#BtnNovo').removeClass('disabled');
                    Me.ExibirView('#MVMain', '#MView_Empty');
                    break;
                case 3: //VISUALIZANDO
                    $('#BtnNovo').removeClass('disabled');
                    if (!_Priv.CurrentState || _Priv.CurrentState.valor === 2) Me.ExibirView('#MVMain', '#MView_Form');
                    break;
            }

            _Priv.CurrentState = Estado;

            console.log(Estado);
        }
    };

    // Retorno de Objeto
    const _Usuario = {
        OnEvento: Me.OnEvento,
        MTR: _MTR

    };

    _MTR.Acoplar(_Usuario);

    Me.Init();
    return _Usuario;
}

JSCore.Pronto((JSCore, $) => {
    window.Usuario = new UsuarioControl(JSCore, $);
});
