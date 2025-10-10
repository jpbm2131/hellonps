/*jshint esversion: 6 */
Validador.AdicionarValidador({
    Nome: 'Username',
    Error: 'Username inválido',
    Validar: (elemento, value, Options, Validador) => {

        Validador.Error = 'Username inválido';
        if (!/^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/.test(value)) return false;

        Validador.Error = elemento.dataset.validatorErrorMsg ?? 'Este username já está em uso';
        if (!elemento.dataset.usernameValido) return false;
        if (elemento.dataset.usernameValido.toLowerCase() !== 'true') return false;

        return true;
    }
});