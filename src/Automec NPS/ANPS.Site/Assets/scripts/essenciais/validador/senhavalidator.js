/*jshint esversion: 6 */
window.Validador.AdicionarValidador({
    Nome: 'senha',
    defaultText: 'Informe a senha',
    Error: null,
    Validar: function (elemento, value, validador, validadorObj, Options) {

        if (!elemento.dataset.validator || elemento.dataset.validator.toLowerCase() !== 'senha') {
            return true;
        }


        if (!elemento.value || elemento.value.length === 0) {
            validadorObj.Error = 'Campo requerido';
            return false;
        }

        const regexTeste = /\s/;
        if (regexTeste.test(elemento.value)) {
            validadorObj.Error = 'A senha não pode conter espaço.';
            return false;
        }

        if (elemento.value.length < 8) {
            validadorObj.Error = 'A senha deve ter no mínimo 8 caracteres.';
            return false;
        }

        return true;

    }
});

window.Validador.AdicionarValidador({
    Nome: 'ConfirmaSenha',
    defaultText: 'Confirme a senha',
    Error: null,
    Validar: function (elemento, value, validador, validadorObj, Options) {

        if (!elemento.dataset.validator || elemento.dataset.validator.toLowerCase() !== 'confirmasenha') {
            return true;
        }


        if (!elemento.value || elemento.value.length === 0) {
            validadorObj.Error = 'Campo requerido';
            return false;
        }

        if (!elemento.dataset.inputValidatorSenhaControl) {
            console.warn("O atributo data-validator-senha-control deve ser definido para esse tipo de validacao.");
        }

        const $Senha = window.$(`#${elemento.dataset.inputValidatorSenhaControl}`);

        if ($Senha.length === 0) {
            console.warn('O atributo data-validator-senha-control contem um id inválido para o campo senha.');
        }


        if ($Senha.val() !== elemento.value) {
            validadorObj.Error = 'A senha não confere.';
            return false;
        }

        return true;

    }
});