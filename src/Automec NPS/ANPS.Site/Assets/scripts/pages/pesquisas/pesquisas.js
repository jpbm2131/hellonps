
'use strict';
const PesquisasControl = function (JSCore, $) {


    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('tr').on('click', Me.OnRowClick);
        },
        OnRowClick: (e) => {

            const PesquisaID = e.currentTarget.dataset.registroId;
            window.location.href = `/pesquisas/${PesquisaID}`;

        }

    };

    // Retorno de Objeto
    const _Pesquisas = {
        //OnEvento: Me.OnEvento

    };

    Me.Init();
    return _Pesquisas;
}

JSCore.Pronto((JSCore, $) => {
    window.Pesquisas = new PesquisasControl(JSCore, $);
});
