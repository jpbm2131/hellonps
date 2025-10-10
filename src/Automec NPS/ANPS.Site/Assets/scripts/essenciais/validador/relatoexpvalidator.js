Validador.AdicionarValidador({
    Nome: 'RelatoEx',
    Error: 'Endereço de site inválido',
    Validar: (elemento, value, Options, Validador) => {

        if (!value || value.length === 0) return false;
        if (value.replace(/\s{2,}/g, ' ').length < 50 || (value.match(/\s{1,}/g)?.length ?? 0) < 5) {
            Validador.Error = 'Escreva um relato mais detalhado';
            return false;
        };

        return true;

    }
});