window.Validador = (function ($) {

    let _Options = {
        ValidarOcultos: false,
        UseBootstrapClass: true,
        ValidacaoCallBack: null,
        AutoFocus: true
    };

    let _ValidadorObj = {};
    let _Validadores = [];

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

    const ValidadorRequerido = {
        Nome: 'Requerido',
        Error: 'Campo Requerido',
        Validar: (elemento, value, Options) => {

            if (elemento.nodeName.toLowerCase() === 'input') {
                if ((elemento.id.endsWith('-selectized') || $(elemento).parent().hasClass('selectize-input'))) {
                    elemento.dataset.selectizeInput = true;
                    return ValidarSelectize(elemento, value, Options);
                }
            }

            if (!elemento.required) return true;

            if (elemento.nodeName.toLowerCase() === 'input' || elemento.nodeName.toLowerCase() === 'textarea') {
                if (elemento.type === 'hidden') {
                    return true;
                }

                if (elemento.dataset.validadorMinLen &&
                    !isNaN(elemento.dataset.validadorMinLen) &&
                    parseInt(elemento.dataset.validadorMinLen) > 0) {

                    if (value.trim().length < parseInt(elemento.dataset.validadorMinLen)) {
                        ValidadorRequerido.Error = elemento.dataset.validadorMinLen ||
                            'O campor deve ter no mínimo ' + elemento.dataset.validadorMinLen + ' caracteres.';
                        return false;
                    } else {
                        return true;
                    }
                }

                return value.trim().length > 0;
            }
            if (elemento.nodeName.toLowerCase() === 'select') {
                const idx = elemento.options.selectedItem || elemento.options.selectedIndex;
                if (idx === -1) {
                    return false;
                }

                const Value = elemento.options[idx].value;
                if (elemento.options[idx] && elemento.options[idx].dataset.nulloption) {
                    return false;
                }

                if ($(elemento).siblings('.select2')) {

                }

                return (Value && (Value.length > 0));
            }

            return true;

        }
    }
    const ValidadorEmail = {
        Nome: 'Email',
        Error: 'Informe um e-mail válido',
        Validar: (elemento, value, Options) => {

            if (!elemento.required && value.trim().length === 0) return true;
            return /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/.test(value);
        }
    }

    const Me = {
        Validar: (Container, Options = null) => {

            let PrimeiroErro = true;

            _Options = $.extend(_Options, Options);

            const $CompsValidacao = Me.CapturarElementosDoForm(Container).not('[data-novalidate="true"]');

            Me.LimparMensagensDeErro(Container);

            if ($CompsValidacao.length === 0) {
                console.warn('Não foi encontrado nenhum elemento de form no container informado para validação. Verifique se o seletor do container está correto.');
                return true;
            }

            let Ret = true;

            $CompsValidacao.each((ElementoIdx, Elemento) => {

                const ElementoValue = Elemento.value;
                const Validator = Elemento.dataset.validator || '';

                const $Elemento = $(Elemento);
                $Elemento.removeClass(['is-valid', 'is-invalid']);

                Elemento.valido = Validator.length > 0 || (!!Elemento.attributes.required);

                if (Elemento.nodeName.toLowerCase() === 'input') {
                    if ((Elemento.id.endsWith('-selectized') || $(Elemento).parent().hasClass('selectize-input'))) {
                        Elemento.valido = Elemento.attributes.required || Me.ChecarSelectizeRequerido(Elemento);
                    }
                }


                let EhElementoValido = Elemento.valido;
                let ValidacaoError = null;

                if (Elemento.dataset.validator) {
                    const ValidadorRefOk = _Validadores.filter(x => x.Nome.toLowerCase() === Elemento.dataset.validator.toLowerCase()).length > 0;
                    if (!ValidadorRefOk) {
                        console.error(`O validador "${Elemento.dataset.validator}" solicitado pelo elemento não está disponível`, '| Elemento:', Elemento);
                    }
                }
                
                _Validadores.forEach((Validador, Validadoridx) => {

                    if (!Elemento.valido) {
                        return;
                    }

                    if (Validador.Nome !== 'Requerido') {

                        if (!Elemento.dataset.validator) {
                            return;
                        }

                        if (Validador.Nome.toLowerCase() !== Elemento.dataset.validator.toLowerCase()) {
                            return;
                        }

                    }

                    const RetValidacao = Validador.Validar(Elemento, ElementoValue, _Options, Validador);

                    if (!RetValidacao) {
                        if (_Options.UseBootstrapClass) {
                            $Elemento.removeClass('is-valid').addClass('is-invalid');
                            if (!Me.FormatarErroParaSelect2($Elemento, RetValidacao)) {
                                if (!Me.FormatarErroParaSelectize($Elemento, RetValidacao, Validador.Error)) {
                                    Me.InserirMensagemDeErro($Elemento, Validador.Error);
                                }
                            };

                        }
                        Elemento.valido = false;
                        ValidacaoError = Validador.Error;
                        Ret = false;
                    }

                    if (_Options.UseBootstrapClass && RetValidacao) {
                        if (!Me.FormatarErroParaSelectize($Elemento, RetValidacao, Validador.Error)) {
                            $Elemento.removeClass('is-invalid').addClass('is-valid');
                        }
                    }

                    EhElementoValido = Elemento.valido;
                });

                if (_Options.AutoFocus) {
                    if (!EhElementoValido && PrimeiroErro) {
                        if ($(Elemento).is(':visible')) {
                            PrimeiroErro = false;
                            Elemento.focus();
                        }
                    }
                }

                if (_Options.ValidacaoCallBack && typeof (_Options.ValidacaoCallBack) === 'function') {
                    _Options.ValidacaoCallBack(Elemento, EhElementoValido, ValidacaoError);
                }

                Elemento.validationReseter = new ResetValicao($, $(Elemento));

            });

            return Ret;

        },
        CapturarElementosDoForm: (Container) => {

            let $Comps = $('input, select, textarea', $(Container));

            if (!_Options.ValidarOcultos) {
                $Comps = $Comps.filter(':visible');
            }

            return $Comps;
        },
        AdicionarValidador: (Validador) => {

            _Validadores.push(Validador);

        },
        LimparMensagensDeErro: ($Container) => {
            $('.js-validacao-feedback', $Container).remove();
            $('.is-valid, .is-invalid').removeClass(['is-valid', 'is-invalid']);
        },
        InserirMensagemDeErro: ($Elemento, Mensagem, Valido) => {

            let $NextEl = $Elemento.next();
            if ($NextEl && $NextEl.hasClass('js-validacao-feedback')) {
                $NextEl.text(Mensagem);
            }

            $NextEl = $(`<div class="js-validacao-feedback validacao-feedback ${(Valido) ? 'valid' : 'invalid'}-feedback">${Mensagem}</div>`);

            if ($Elemento.get(0).nodeName.toLowerCase() === 'select') {
                if ($Elemento.next().hasClass('select2')) {
                    $NextEl.insertAfter($Elemento.next());
                } else {
                    $NextEl.insertAfter($Elemento);
                }
            } else {
                $NextEl.insertAfter($Elemento);
            }


        },
        FormatarErroParaSelect2($Elemento, Valido) {

            if ($Elemento.get(0).nodeName.toLowerCase() !== 'select') {
                return false;
            }

            if (!$Elemento.next().hasClass('select2')) {
                return false;
            }

            const $Select2 = $Elemento.next();

            if (!Valido) {
                $Select2.removeClass('is-valid').addClass('is-invalid');
            } else {
                $Select2.removeClass('is-invalid').addClass('is-valid');
            }

            return true;

        },
        FormatarErroParaSelectize: ($Elemento, Valido, Mensagem) => {

            if (!$Elemento.get(0).dataset.selectizeInput) {
                return false;
            }

            $Elemento.parent().addClass(Valido ? 'is-valid' : 'is-invalid');

            let $SelectizeContainer = $Elemento.closest('.selectize-control');
            if ($SelectizeContainer.next() && $SelectizeContainer.next().hasClass('js-validacao-feedback')) {
                $SelectizeContainer.next().text(Mensagem);
                return true;
            }
            if (!Valido) {
                const ErroFdbk = $(`<div class="js-validacao-feedback validacao-feedback ${(Valido) ? 'valid' : 'invalid'}-feedback">${Mensagem}</div>`);

                $SelectizeContainer.append(ErroFdbk);
            }
            return true;


        },
        ChecarSelectizeRequerido: (Elemento) => {
            return !!$(Elemento).closest('.selectize-control').prev()[0].attributes.required;
        }
    }

    Me.AdicionarValidador(ValidadorRequerido);
    Me.AdicionarValidador(ValidadorEmail);

    _ValidadorObj = {
        Validar: Me.Validar,
        AdicionarValidador: Me.AdicionarValidador,
        Limpar: Me.LimparMensagensDeErro
    }

    Object.defineProperties(_ValidadorObj,
        {
            'Options': {
                get: () => {
                    return _Options;
                }
            },
            'Validadores': {
                get: () => {
                    return _Validadores;
                }
            }
        });

    return _ValidadorObj;

})(window.$);

function ResetValicao($, $Control) {

    $Control.on('change', (e) => {

        const $El = $(e.currentTarget);
        const $FeedBack = $El.siblings('.js-validacao-feedback');
        if ($FeedBack.length > 0) {
            $FeedBack.remove();
        }

        if ($El.get(0).nodeName.toLowerCase() === 'select') {
            if ($El.next().hasClass('select2')) {
                const $Select2 = $El.next();
                $Select2.removeClass(['is-valid', 'is-invalid']);
            }
        }


        $El.removeClass(['is-valid', 'is-invalid']);
        e.currentTarget.validationReseter = null;

    });

}