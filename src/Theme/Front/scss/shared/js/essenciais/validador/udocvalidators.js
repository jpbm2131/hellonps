/*jshint esversion: 6 */
const UDocValidators = {
    ValidarCPF: function (elemento) {

        // Remove caracteres especiais do valor
        let value = elemento.value.replace(/([~!@#$%^&*()_+=`{}\[\]\-|\\:;'<>,.\/? ])+/g, '');

        // verifica se o valor tem 11 digitos apenas
        if (value.length !== 11) {
            return false;
        }

        let sum = 0, i;

        let firstCN = parseInt(value.substring(9, 10), 10);

        let secondCN = parseInt(value.substring(10, 11), 10);

        let checkResult = function (sum, cn) {
            var result = (sum * 10) % 11;
            if ((result === 10) || (result === 11)) {
                result = 0;
            }
            return (result === cn);
        };

        if (value === '' ||
            value === '00000000000' ||
            value === '11111111111' ||
            value === '22222222222' ||
            value === '33333333333' ||
            value === '44444444444' ||
            value === '55555555555' ||
            value === '66666666666' ||
            value === '77777777777' ||
            value === '88888888888' ||
            value === '99999999999'
        ) {
            return false;
        }

        for (i = 1; i <= 9; i++) {
            sum = sum + parseInt(value.substring(i - 1, i), 10) * (11 - i);
        }

        if (checkResult(sum, firstCN)) {
            sum = 0;
            for (i = 1; i <= 10; i++) {
                sum = sum + parseInt(value.substring(i - 1, i), 10) * (12 - i);
            }
            return checkResult(sum, secondCN);
        }
        return false;

    },

    ValidarCNPJ: function (elemento) {

        let value = elemento.value.replace(/[^\d]+/g, '');

        if (value.length !== 14) {
            return false;
        }

        // Elimina values invalidos conhecidos
        if (value === '00000000000000' ||
            value === '11111111111111' ||
            value === '22222222222222' ||
            value === '33333333333333' ||
            value === '44444444444444' ||
            value === '55555555555555' ||
            value === '66666666666666' ||
            value === '77777777777777' ||
            value === '88888888888888' ||
            value === '99999999999999') {
            return false;
        }

        // Valida DVs
        var tamanho = (value.length - 2);
        var numeros = value.substring(0, tamanho);
        var digitos = value.substring(tamanho);
        var soma = 0;
        var pos = tamanho - 7;

        for (var i = tamanho; i >= 1; i--) {
            soma += numeros.charAt(tamanho - i) * pos--;
            if (pos < 2) {
                pos = 9;
            }
        }

        var resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;

        if (resultado !== parseInt(digitos.charAt(0), 10)) {
            return false;
        }

        tamanho = tamanho + 1;
        numeros = value.substring(0, tamanho);
        soma = 0;
        pos = tamanho - 7;

        for (var il = tamanho; il >= 1; il--) {
            soma += numeros.charAt(tamanho - il) * pos--;
            if (pos < 2) {
                pos = 9;
            }
        }

        resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;

        if (resultado !== parseInt(digitos.charAt(1), 10)) {
            return false;
        }

        return true;

    }
}

Validador.AdicionarValidador({
    Nome: 'UDoc',
    Error: 'Documento inválido',
    Validar: (elemento, value, Options) => {

        if (!elemento.value || elemento.value.length === 0) {
            this.Error = 'Campo requerido';
            return false;
        }

        let ret = UDocValidators.ValidarCPF(elemento);
        if (ret) { return true; }

        ret = UDocValidators.ValidarCNPJ(elemento);
        if (ret) { return true };

        return false;
    }
});
Validador.AdicionarValidador({
    Nome: 'CPF',
    Error: 'CPF inválido',
    Validar: (elemento, value, Options) => {

        if (!elemento.value || elemento.value.length === 0) {
            this.Error = 'Campo requerido';
            return false;
        }

        return UDocValidators.ValidarCPF(elemento);
    }
});
Validador.AdicionarValidador({
    Nome: 'CNPJ',
    Error: 'CNPJ inválido',
    Validar: (elemento, value, Options) => {

        if (!elemento.value || elemento.value.length === 0) {
            this.errorText = 'Campo requerido';
            return false;
        }

        return UDocValidators.ValidarCNPJ(elemento);

    }
});