const SearchControl = function ($, Container) {

    let _CallBackRetorno = null;
    let _FiltrosDisponiveis = [];
    let _FiltroSelecionado = null;
    let _DebounceTimeout = null;
    let _IndexSugestaoAtiva = -1;

    const $Container = $(Container);

    const $Input = $('.js-busca-textfield', $Container);
    const $Tag = $('.js-filtro-tag', $Container);
    const $Sugestoes = $('.js-sugestoes', $Container);

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $Input.on('input', Me.OnTxtInput);
            $Input.on('keydown', Me.OnKeyDown);
            $Sugestoes.on('click', 'li', function () {
                const Filtro = $(this).text();
                Me.SelecionarFiltro(Filtro);
            });
        },
        OnTxtInput: (E) => {
            const Valor = $Input.val();

            if (_FiltroSelecionado) return;

            // Debounce
            clearTimeout(_DebounceTimeout);
            _DebounceTimeout = setTimeout(() => {
                const Termo = Me.RemoverAcentos(Valor.trim().toLowerCase());

                const Resultados = _FiltrosDisponiveis.filter(F => {
                    return Me.RemoverAcentos(F.toLowerCase()).startsWith(Termo);
                });

                Me.RenderizarSugestoes(Resultados);
            }, 200); // tempo de espera (ms)
        },
        OnKeyDown: (E) => {
            const Valor = $Input.val();

            if (E.key === ':' && !_FiltroSelecionado) {
                const FiltroDigitado = Valor.trim();
                const Normalizado = Me.RemoverAcentos(FiltroDigitado.toLowerCase());

                //Procurar sugestão exata ou única correspondente
                const Candidatos = _FiltrosDisponiveis.filter(F =>
                    Me.RemoverAcentos(F.toLowerCase()).startsWith(Normalizado)
                );

                if (Candidatos.length === 1) {
                    Me.SelecionarFiltro(Candidatos[0]);
                    E.preventDefault();
                } else {
                    // Não permite transformar em filtro inválido
                    E.preventDefault(); //Bloqueia o ":" visual
                }
            }

            if (E.key === 'Enter' && _FiltroSelecionado) {
                const Termo = Valor.trim();
                if (Termo.length > 0 && _CallBackRetorno) {
                    _CallBackRetorno({ filtro: _FiltroSelecionado, search: Termo });
                    $Input.val('');
                }
                E.preventDefault();
            }

            if (E.key === 'Backspace' && Valor === '' && _FiltroSelecionado) {
                Me.ResetarFiltro();
                E.preventDefault();
            }

            if (!_FiltroSelecionado) {

                const Itens = $Sugestoes.find('li');

                if (E.key === 'ArrowDown') {
                    _IndexSugestaoAtiva = (_IndexSugestaoAtiva + 1) % Itens.length;
                    Me.HighlightSugestao(_IndexSugestaoAtiva);
                    E.preventDefault();
                }

                if (E.key === 'ArrowUp') {
                    _IndexSugestaoAtiva = (_IndexSugestaoAtiva - 1 + Itens.length) % Itens.length;
                    Me.HighlightSugestao(_IndexSugestaoAtiva);
                    E.preventDefault();
                }

                if (E.key === 'Enter' && _IndexSugestaoAtiva >= 0) {
                    Me.SelecionarSugestaoAtiva();
                    E.preventDefault();
                }

                if (E.key === 'Escape') {
                    $Sugestoes.hide();
                    _IndexSugestaoAtiva = -1;
                    E.preventDefault();
                }
            }

        },
        RenderizarSugestoes: (Sugestoes) => {
            if (Sugestoes.length === 0) {
                $Sugestoes.hide();
                return;
            }

            const Termo = Me.RemoverAcentos($Input.val().trim().toLowerCase());

            $Sugestoes.empty();
            Sugestoes.forEach(Filtro => {
                const Nome = Filtro;
                const Inicio = Nome.slice(0, Termo.length);
                const Restante = Nome.slice(Termo.length);

                $Sugestoes.append(
                    `<li class="search-suggestion-item" data-filtro="${Filtro}">
                        <strong>${Inicio}</strong>${Restante}
                    </li>`
                );
            });

            $Sugestoes.show();
            Me.HighlightSugestao(0); // sempre começa do topo
        },
        SelecionarFiltro: (Filtro) => {
            _FiltroSelecionado = Filtro;
            $Tag.text(Filtro + ':').show();
            $Sugestoes.hide();
            $Input.val('').focus();
        },
        ResetarFiltro: () => {
            _FiltroSelecionado = null;
            $Tag.hide().text('');
            $Input.val('').focus();
            $Sugestoes.hide();
        },
        RegistrarFiltros: (Filtros) => {
            _FiltrosDisponiveis = Filtros;
        },
        RegistrarCallBackDeRetorno: (CallBack) => {
            _CallBackRetorno = CallBack;
        },
        RemoverAcentos: (Texto) => {
            return Texto.normalize('NFD').replace(/[\u0300-\u036f]/g, '');
        },
        HighlightSugestao: (Index) => {
            const Itens = $Sugestoes.find('li');
            Itens.removeClass('active');

            if (Index >= 0 && Index < Itens.length) {
                $(Itens[Index]).addClass('active');
                _IndexSugestaoAtiva = Index;
            } else {
                _IndexSugestaoAtiva = -1;
            }
        },
        SelecionarSugestaoAtiva: () => {
            const Itens = $Sugestoes.find('li');
            if (_IndexSugestaoAtiva >= 0 && _IndexSugestaoAtiva < Itens.length) {
                const Filtro = $(Itens[_IndexSugestaoAtiva]).data('filtro');
                Me.SelecionarFiltro(Filtro);
            }
        }

    };

    const _SearchControl = {
        IniciarFiltros: Me.RegistrarFiltros,
        OnSearchCallBack: Me.RegistrarCallBackDeRetorno
    };

    Me.Init();
    return _SearchControl;
};


$().ready(() => {
    console.log('Ready');
    const Busca = SearchControl($);
    Busca.IniciarFiltros(['Nome', 'E-mail', 'CPF', 'CNPJ']);
    Busca.OnSearchCallBack((Dados) => {
        console.log('Busca emitida:', Dados);
    });
});