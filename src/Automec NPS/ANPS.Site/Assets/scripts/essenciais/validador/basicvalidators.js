/*jshint esversion: 6 */
Validador.AdicionarValidador({
    Nome: 'Telefone',
    Error: 'Telefone inválido',
    Validar: (elemento, value, Options) => {

        if (!value || value.length === 0) return true;

        return /^\(\d\d\)\s9?\d{4}\-\d{4}$/.test(value);
    }
});
Validador.AdicionarValidador({
    Nome: 'Site',
    Error: 'Endereço de site inválido',
    Validar: (elemento, value, Options) => {

        /*
         * Este processador não analisa URL, e sim url simples como endereço de site comercial
         */

        if (!value || value.length === 0) return true;

        return /^(https:)(\/\/)([\w]*)?([\d\w\.-]+)?(\/[\w-]*)*?$/.test(value);
    }
});

function ValidarSelectize(elemento, value, Options) {

    const ValidadorElement = $(elemento).closest('.selectize-control').prev()[0];

    if (!ValidadorElement.attributes.required && !elemento.attributes.required) return true;

    const idx = ValidadorElement.options.selectedItem || ValidadorElement.options.selectedIndex;
    if (idx === -1) {
        return false;
    }

    const Value = ValidadorElement.options[idx].value;
    if (ValidadorElement.options[idx] && ValidadorElement.options[idx].dataset.nulloption) {
        return false;
    }

    return (Value && (Value.length > 0));
}

const ValidadorEmail = {
    Nome: 'Email',
    Error: 'Informe um e-mail válido',
    Validar: (elemento, value, Options) => {

        if (!elemento.required && value.trim().length === 0) return true;
        return /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/.test(value);
    }
}

Validador.AdicionarValidador(ValidadorEmail);
Validador.AdicionarValidador(ValidarSelectize);
