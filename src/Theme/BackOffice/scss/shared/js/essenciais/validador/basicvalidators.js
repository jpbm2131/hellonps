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
