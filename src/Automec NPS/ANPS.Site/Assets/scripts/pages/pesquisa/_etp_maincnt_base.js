'use strict';
const EtapaBaseControl = function (JSCore, $, MTR, Opts) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.EtapaBase;
    //const _Token = JSCore.API.Token;

    Opts = Opts || {};

    const _MyID = Opts.id ?? JSCore.Utils.GUID();

    const _Priv = {
        EhBloqueado: true,
        CKEditor: null
    };

    const Me = {
        Init: () => {
            Me.BindEvents();

            const Titulo = Opts.titulo ?? 'Etapa';

            $('#EtapaTitulo')
                .prop('contenteditable', true)
                .text(Titulo)
                .attr('data-current-val', Titulo);

        },
        BindEvents: () => {
            $('#chkRequerido').on('change', Me.OnRequeridoChanged);
            $('#EtapaTitulo').on('input', Me.OnTituloChange).on('keydown', Me.TituloKeyDown);
        },
        OnRequeridoChanged: () => {
            _Priv.EhBloqueado = true;
            MTR.BloquearControles();
        },
        IniciarEditor: (Selector, Conteudo) => {

            return new Promise((Aceito) => {


                const LICENSE_KEY = 'GPL'; // or <YOUR_LICENSE_KEY>.

                //                plugins: [AutoLink, Autosave, Bold, Emoji, Essentials, Highlight, Italic, Link, Mention, Paragraph, Underline],

                const EditorConfig = {
                    toolbar: {
                        items: ['undo', 'redo', '|', 'bold', 'italic', 'underline', '|', 'emoji', 'link', 'highlight'],
                        shouldNotGroupWhenFull: false
                    },
                    plugins: [
                        window.CKEDITOR.AutoLink,
                        window.CKEDITOR.Emoji,
                        window.CKEDITOR.Bold,
                        window.CKEDITOR.Autosave,
                        window.CKEDITOR.Essentials,
                        window.CKEDITOR.Highlight,
                        window.CKEDITOR.Link,
                        window.CKEDITOR.Italic,
                        window.CKEDITOR.Mention,
                        window.CKEDITOR.Paragraph,
                        window.CKEDITOR.Underline,
                    ],
                    initialData: Conteudo ?? '',
                    language: 'pt-br',
                    licenseKey: LICENSE_KEY,
                    link: {
                        addTargetToExternalLinks: true,
                        defaultProtocol: 'https://',
                        decorators: {
                            toggleDownloadable: {
                                mode: 'manual',
                                label: 'Downloadable',
                                attributes: {
                                    download: 'file'
                                }
                            }
                        }
                    },
                    placeholder: 'Entre com o texto da etapa',
                    translations: [window.CKEDITOR_TRANSLATIONS]
                };

                const El = $(Selector)[0];

                if (El.CKEditoOk) {
                    Aceito();
                    return;
                }

                window.CKEDITOR.BalloonEditor.create(El, EditorConfig).then((Editor) => {
                    El.CKEditoOk = true;
                    _Priv.CKEditor = Editor;
                    _Priv.CKEditor.model.document.on('change:data', Me.CkEditoAlterado);
                    Aceito(Editor);
                });
            });

        },
        ObterDadosBase: (Tipo) => {

            if (!Tipo) throw (error('O tipo da etapa não foi definido'));

            const Ret = {
                id: _MyID,
                tipo: Tipo,
                titulo: $('#EtapaTitulo').text(),
                requerida: false
            }

            if (_Priv.CKEditor) Ret.descricao = _Priv.CKEditor.getData();
            if ($('#chkRequerido').length > 0) Ret.requerida = $('#chkRequerido').is(':checked');

            return Ret;
        },
        CkEditoAlterado: (e) => {
            if (_Priv.EhBloqueado) return;
            _Priv.EhBloqueado = true;
            MTR.BloquearControles();
        },
        Desbloquear: () => {
            _Priv.EhBloqueado = false;
        },
        OnTituloChange: () => {
            _Priv.EhBloqueado = true;
            MTR.BloquearControles();
        },
        TituloKeyDown: (e) => {

            if (e.keyCode === 13) {
                e.preventDefault();
                e.currentTarget.dataset.currentVal = e.currentTarget.innerText;
                e.currentTarget.blur();
            }

            if (e.keyCode === 27) {
                e.preventDefault();
                e.currentTarget.innerText = e.currentTarget.dataset.currentVal;
                e.currentTarget.blur();
            }

        },
        Validar: (ValidarInternoCallBack) => {

            $('.is-invalid').removeClass('is-invalid');

            let Ret = true;

            if (_Priv.CKEditor) {
                if (!Me.EhCkDocValido()) {
                    $('.ck', $('#MVProps_Props')).addClass('ck-invalido');
                    Ret = false;
                } else {
                    $('.ck', $('#MVProps_Props')).addClass('ck-valido');
                }
            }

            if (ValidarInternoCallBack) Ret = Ret & ValidarInternoCallBack();


            return Ret;

        },
        EhCkDocValido: function () {

            const Html = _Priv.CKEditor.getData().trim();
            if (!Html) return false;

            const Doc = new DOMParser().parseFromString(Html, 'text/html');
            const Text = Doc.body.textContent.replace(/\u200B/g, '').trim(); // remove espaços e zero-width
            return Text.length > 0;

        },
        DefinirConteudoCKEditor: async (Selector, Valor) => {

            if (!_Priv.CKEditor) {
                await Me.IniciarEditor(Selector, Valor);
            } else {
                _Priv.CKEditor.setData(Valor);
            }

        },
        OnEvento: (Evento, Ctx) => {
            switch (Evento.toLowerCase()) {
                case 'controle_bloqueado':
                    _Priv.EhBloqueado = true;
                    break;
            }
        },
    };

    // Retorno de Objeto
    const _EtapaBase = {
        OnEvento: Me.OnEvento,
        Ativar: Me.Init,
        IniciarEditor: Me.IniciarEditor,
        ObterDadosBase: Me.ObterDadosBase,
        Desbloquear: Me.Desbloquear,
        Validar: Me.Validar,
        DefinirConteudoCKEditor: Me.DefinirConteudoCKEditor
    };

    Object.defineProperties(_EtapaBase,
        {
            EhBloqueado: {
                get: () => {
                    return _Priv.EhBloqueado;
                }
            },
            ID: {
                get: () => {
                    return _MyID;
                }
            }

        });

    MTR.Acoplar(_EtapaBase);

    return _EtapaBase;
}
