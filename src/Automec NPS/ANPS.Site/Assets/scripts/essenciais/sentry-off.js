const Log = (() => {

    const _LogRet = {

        SetarVars: () => { },
        SetarContexto: () => { },
        AddVar: () => { return _LogRet; },
        CriarContexto: () => { return _LogRet; },
        Information: (Mensagem) => { console.log(Mensagem) },
        Warning: (Mensagem) => { console.warn(Mensagem) },
        Error: (Mensagem) => { console.error(Mensagem) },
        Fatal: (Mensagem) => { console.error(Mensagem) }

    }

    return _LogRet;

})();