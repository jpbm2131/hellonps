
'use strict';
const CampanhasControl = function (JSCore, $) {

    //const _MTR = new CampanhasMTR(JSCore);
    //const _Templates = window.Templates.Campanhas;

    //const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('.js-card').on('click', Me.OnTRClick);
        },
        OnTRClick: (e) => {
            window.location.href = `/campanha/${e.currentTarget.dataset.id}`;
        }
    };

    // Retorno de Objeto
    const _Campanhas = {
        //OnEvento: Me.OnEvento

    };


    Me.Init();
    return _Campanhas;
}

JSCore.Pronto((JSCore, $) => {
    window.Campanhas = new CampanhasControl(JSCore, $);
});
