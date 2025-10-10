window.Templates = window.Templates || {};
window.Templates.Departamentos = {

    UltimasCampanhas: (Campanhas) => {

        if (!Campanhas || Campanhas.length === 0) {
            return `
                <li class="py-1 li-full esmaecido text-center">
                    <i class="fa-light fa-bolt-slash fa-2x d-block"></i>
                   <div>Não há campanhas criadas</div>
                </li>
            `;
        }

        return Campanhas.map(X => {
            return `
                <li>
                    <small class="esmaecido">${window.JSCore.Utils.ToDate(X.criacao, true, false)}</small>
                    <a href="/campanha/${X.registroID}">${X.nome}</a>
                </li>
            `;

        });


    },
    UsuariosLivres: (Usuarios) => {

        if (!Usuarios || Usuarios.length === 0) {
            return `
                <li class="py-1 li-full esmaecido text-center">
                    <i class="fa-light fa-users-slash fa-2x d-block"></i>
                   <div>Não há usuários livres</div>
                </li>
            `;
        }

        return Usuarios.map(X => {
            return `
                <li class="py-1">
                    <div class="d-flex justify-content-between pe-2">
                        <div><i class="fa-light fa-user me-2"></i><span class="js-usr-nome" data-id="${X.registroID}">${X.nome}</span></div>
                        <div><a href="#" data-id="${X.registroID}" data-tipo="operador">Operador</a> | <a href="#"  data-id="${X.registroID}" data-tipo="gestor">Gestor</a></div>
                    </div>
                </li>
            `;

        });
    },
    Operadores: (Usuarios) => {

        if (!Usuarios || Usuarios.length === 0) {
            return `
                <li class="py-1 li-full esmaecido text-center">
                    <i class="fa-light fa-link-slash fa-2x d-block"></i>
                   <div>Nenhum operador atribuído</div>
                </li>
            `;
        }

        return Usuarios.map(X => {
            return `
                <li class="py-1">
                    <div class="d-flex justify-content-between pe-2">
                        <div><i class="fa-light fa-user me-2"></i><span class="js-usr-nome" data-id="${X.registroID}">${X.nome}</span></div>
                        <div><a href="#" data-id="${X.registroID}">Remover</a></div>
                    </div>
                </li>
            `;

        });
    },
    Gestores: (Usuarios) => {

        if (!Usuarios || Usuarios.length === 0) {
            return `
                <li class="py-1 li-full esmaecido text-center">
                    <i class="fa-light fa-link-slash fa-2x d-block"></i>
                   <div>Nenhum gestor atribuído</div>
                </li>
            `;
        }

        return Usuarios.map(X => {
            return `
                <li class="py-1" data-id="${X.registroID}">
                    <div class="d-flex justify-content-between pe-2">
                        <div><i class="fa-light fa-user me-2"></i><span class="js-usr-nome" data-id="${X.registroID}">${X.nome}</span></div>
                        <div><a href="#" data-id="${X.registroID}">Remover</a></div>
                    </div>
                </li>
            `;

        });
    }
}