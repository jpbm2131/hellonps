
'use strict';
//const ReportMTR = function (JSCore) {

//    const Ret = JSCore.Pipeline;

//    Ret.Funcao1 = (Ctx) => { Ret.Publicar('evento1', Ctx); }
//    Ret.Funcao2 = (Ctx) => { Ret.Publicar('evento2', Ctx); }
//    //Outros Comandos Aqui

//    return Ret;

//}
const ReportControl = function (JSCore, $) {

    //const _MTR = new ReportMTR(JSCore);
    //const _Templates = window.Templates.Report;

    //const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

            JSCore.Popup.Modal.AutoFocusOnOpen();



        },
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
    const _Report = {
        //OnEvento: Me.OnEvento

    };

    Me.Init();
    return _Report;
}

JSCore.Pronto((JSCore, $) => {
    window.Report = new ReportControl(JSCore, $);
});

//// === INSIRA SEU JSON AQUI ===
//const data = CarregarJsonDados();

//// === NPS: passe um valor 0–10 ou derive de uma etapa ===
//// Exemplo: se você só tem escala 1–5, converta para 0–10.
//const etapaSatisfacao = data.find(d => d.Tipo === 9); // "De 1 a 5..."
//const npsValue = etapaSatisfacao ? Math.round((Number(etapaSatisfacao.Resposta || 0) / 5) * 10) : null;

//function paintNps(v) {
//    const scoreEl = document.getElementById('npsScore');
//    const labelEl = document.getElementById('npsLabel');
//    if (v == null || isNaN(v)) { scoreEl.textContent = '—'; labelEl.textContent = 'indisponível'; return; }
//    scoreEl.textContent = v + ' / 10';

//    // Classificação NPS: 0–6 detrator, 7–8 neutro, 9–10 promotor
//    let cls = 'text-bg-secondary', lbl = 'Neutro';
//    if (v <= 6) { cls = 'text-bg-danger'; lbl = 'Detrator'; }
//    else if (v <= 8) { cls = 'text-bg-warning'; lbl = 'Neutro'; }
//    else { cls = 'text-bg-success'; lbl = 'Promotor'; }
//    labelEl.className = 'badge rounded-pill ' + cls;
//    labelEl.textContent = lbl;

//    // Barras exemplificativas com 1 resposta
//    document.getElementById('barDetrator').style.width = (v <= 6 ? 100 : 0) + '%';
//    document.getElementById('barNeutro').style.width = (v >= 7 && v <= 8 ? 100 : 0) + '%';
//    document.getElementById('barPromotor').style.width = (v >= 9 ? 100 : 0) + '%';
//}
//paintNps(npsValue);

//// === Render das etapas ===
//const etapasEl = document.getElementById('etapas');
//data.forEach(item => {
//    const col = document.createElement('div');
//    col.className = 'col';
//    const muted = /^\[.*\]$/.test(String(item.StrResposta || '').trim());
//    col.innerHTML = `
//        <div class="card etapa-card border-0 shadow-sm">
//          <div class="card-body d-flex gap-3">
//            <img class="tipo-icon rounded" src="img/tipos/${item.Tipo}.png" alt="Tipo ${item.Tipo}" onerror="this.style.visibility='hidden'">
//            <div class="w-100">
//              <div class="d-flex justify-content-between align-items-baseline">
//                <div class="fw-semibold">${escapeHtml(item.Nome)} #${item.EtapaNumero ?? ''}</div>
//                <span class="badge text-bg-light border">Tipo ${item.Tipo}</span>
//              </div>
//              <div class="mt-1 small text-secondary etapa-texto">${escapeHtml(item.Texto || '')}</div>
//              <hr class="my-2">
//              <div class="${muted ? 'muted-answer' : ''}">
//                <i class="bi bi-chat-right-quote me-1"></i>
//                <span>${escapeHtml(item.StrResposta ?? '—')}</span>
//              </div>
//            </div>
//          </div>
//        </div>`;
//    etapasEl.appendChild(col);
//});

//// util
//function escapeHtml(s) {
//    return String(s).replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]));
//}