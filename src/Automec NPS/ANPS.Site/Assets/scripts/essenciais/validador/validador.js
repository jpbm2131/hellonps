window.Validador = (function ($) {

    let _Options = {
        ValidarOcultos: false,
        UseBootstrapClass: true,
        ValidacaoCallBack: null,
        AutoFocus: true
    };

    let _ValidadorObj = {};
    let _Validadores = [];

    const Me = {
        Validar: (Container, Options = null) => {

            _Options = $.extend(_Options, Options);

            const $FormInputs = Me.CapturarElementosDoForm(Container).not('[data-novalidate="true"]');

            Me.LimparMensagensDeErro(Container);

            if ($FormInputs.length === 0) {
                console.warn('Não foi encontrado nenhum elemento de form no container informado para validação. Verifique se o seletor do container está correto.');
                return true;
            }

            let Ret = true;
            let ElementoDeFoco = null;

            $FormInputs.each((_, Elemento) => {

                const ElementoValue = Elemento.value;
                const ValidatorNome = (Elemento.dataset.validator || '').toLowerCase();

                if (ValidatorNome === 'none') return;

                const $Elemento = $(Elemento);

                Me.ResetElemento($Elemento);

                if (!Me.ValidarRequerido($Elemento)) {
                    Ret = false;
                    return;
                }

                if (ValidatorNome.length === 0) {
                    Me.SetarValido($Elemento);
                    Me.DispararValidacaoCallBack($Elemento, true);
                    return;
                }

                const CurValidator = _Validadores.find(X => X.Nome.toLowerCase() === ValidatorNome);

                if (!CurValidator) {
                    console.error(`O validador "${ValidatorNome}" solicitado pelo elemento não está disponível`, '| Elemento:', Elemento);
                    Me.Invalidar($Elemento, 'Validador indisponível');
                    Ret = false;
                    return;
                }

                try {
                    const RetValidacao = CurValidator.Validar(Elemento, ElementoValue, _Options, Validador);
                    (!RetValidacao) ? Me.Invalidar($Elemento, Validador.Error) : Me.OkValidado($Elemento);
                    if (!RetValidacao) {
                        Ret = false;
                        if (!ElementoDeFoco) ElementoDeFoco = Elemento;
                    }
                } catch (e) {
                    console.error(e);
                    Me.Invalidar($Elemento, 'Ocorreu um erro no validador');
                    Ret = false;
                    return;
                }

            });

            if (!Ret && _Options.AutoFocus && ElementoDeFoco) {
                if ($(ElementoDeFoco).is(':visible')) ElementoDeFoco.focus();
            }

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
            $('.is-valid, .is-invalid', $Container).removeClass(['is-valid', 'is-invalid']);
        },
        InserirMensagemDeErro: ($Elemento, Mensagem, Valido) => {

            const CustomFdbk = $Elemento[0].dataset.erroFeedback;

            if (CustomFdbk) {
                if (CustomFdbk.length === 0 || CustomFdbk === '#') return;
                const $FdbkEl = $(CustomFdbk);
                $FdbkEl.text(Mensagem);
                $FdbkEl.addClass(`js-validacao-feedback validacao-feedback ${(Valido) ? 'valid' : 'invalid'}-feedback`).removeClass('d-none').css('display', 'block');
                return;
            }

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
                $SelectizeContainer.next().text(Mensagem || '');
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
        },
        ValidarRequerido: ($Elemento) => {

            const Elemento = $Elemento[0];

            if (Elemento.nodeName.toLowerCase() === 'input') {
                if ((Elemento.id.endsWith('-selectized') || $(Elemento).parent().hasClass('selectize-input'))) {
                    const EhValido = Elemento.attributes.required || Me.ChecarSelectizeRequerido(Elemento);
                    if (EhValido) return true;
                }
                else {
                    if (!Elemento.attributes.required || Elemento.value.length > 0) return true;
                }
            }

            if (!Elemento.attributes.required) return true;

            if (Elemento.nodeName.toLowerCase() === 'select') {

                if (Elemento.selectedIndex >= 0) {
                    const Opt = Elemento.options[Elemento.selectedIndex];
                    if (!Opt.dataset.nulloption && Opt.value.length > 0) return true;
                }

            }

            if (Elemento.nodeName.toLowerCase() === 'textarea') {
                if (!Elemento.attributes.required || Elemento.value.length > 0) return true;
            }

            Me.Invalidar($Elemento, 'Campo requerido');

        },
        OkValidado: ($Elemento) => {
            Me.SetarValido($Elemento);
            Me.DispararValidacaoCallBack($Elemento, true);
        },
        Invalidar: ($Elemento, Erro) => {
            Me.SetarInvalido($Elemento, Erro);
            Me.DispararValidacaoCallBack($Elemento, false, Erro);
            Me.InputarReseter($Elemento);
        },
        SetarInvalido: ($Elemento, Erro) => {

            if (_Options.UseBootstrapClass) {
                $Elemento.removeClass('is-valid').addClass('is-invalid');
                if (!Me.FormatarErroParaSelect2($Elemento, false)) {
                    if (!Me.FormatarErroParaSelectize($Elemento, false, Erro)) {
                        Me.InserirMensagemDeErro($Elemento, Erro);
                    }
                };

            }

            $Elemento[0].valido = false;
        },
        SetarValido: function ($Elemento) {

            if (_Options.UseBootstrapClass) {
                if (!Me.FormatarErroParaSelectize($Elemento, true)) {
                    $Elemento.removeClass('is-invalid').addClass('is-valid');
                }
            }

            $Elemento[0].valido = true;
        },
        DispararValidacaoCallBack: (Elemento, EhValido, ValidacaoErroMsg) => {
            if (_Options.ValidacaoCallBack && typeof (_Options.ValidacaoCallBack) === 'function') {
                _Options.ValidacaoCallBack(Elemento, EhValido, ValidacaoErroMsg);
            }
        },
        InputarReseter: ($Elemento) => {
            $Elemento[0].validationReseter = new ResetValicao($, $Elemento);
        },
        ResetElemento: function ($Elemento) {

            $Elemento.removeClass(['is-valid', 'is-invalid']);
            const Reseter = $Elemento[0].validationReseter;
            if (Reseter) Reseter.Destroy();
        }

    }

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

    let _$Control = $Control;
    let _Evento = null;

    const OnChange = (e) => {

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
        e.currentTarget.validationReseter.Destroy();

    };

    if ($Control[0].nodeName.toLowerCase() === 'input') {
        _Evento = 'input';
    } else {
        _Evento = 'change';
    }

    $Control.on(_Evento, OnChange);

    this.Destroy = () => {
        _$Control.off(_Evento, OnChange);
        _$Control[0].validationReseter = null;
        _$Control = null;
    };

}