const MenuMakerControl = function (JSCore, $, AutoInit = true) {


    //ENUMS
    let ENUM_Colunas = {};

    (function (Enum) {
        Enum[Enum['TITULO'] = 0] = 'TITULO';
        Enum[Enum['LINK'] = 1] = 'LINK';
        Enum[Enum['ICONE'] = 2] = 'ICONE';
        Enum[Enum['PERMISSOES'] = 3] = 'PERMISSOES';
        Enum[Enum['CLASSE_ACESSO'] = 4] = 'CLASSE_ACESSO';
        Enum[Enum['INICIO_GRUPO'] = 5] = 'INICIO_GRUPO';

    })(ENUM_Colunas);

    let _ImportModal;


    const Me = {
        Init: () => {

            Me.InitTreeView();
            Me.BindEvents();

        },
        BindEvents: () => {

            $('.js-btn-add-menu').on('click', Me.CriarMenu);
            $('#btnExport').on('click', Me.ExportarMenu);
            $('#btnImport').on('click', Me.IniciarImport);

        },
        InitTreeView: () => {

            $('#TreeView')
                .fancytree({
                    titlesTabbable: true, // Add all node titles to TAB chain
                    quicksearch: false, // Jump to nodes when pressing first character
                    defaultKey: JSCore.GUID,
                    generateIds: true,
                    idPrefix: '',
                    debugLevel: 0,
                    source: [
                        {
                            id: JSCore.GUID(), title: 'Menu Inicial', Link: null, Icone: null, Permissoes: null, InicioDeGrupo: false
                        }],
                    strings: { loading: 'Carregando...', loadError: 'Erro de Carga!', moreData: 'Mais...', noData: 'Sem Dados.' },
                    extensions: ['edit', 'dnd5', 'table', 'gridnav'],

                    dnd5: {
                        preventVoidMoves: true,
                        preventRecursion: true,
                        autoExpandMS: 400,
                        dragStart: function (node, data) {
                            return true;
                        },
                        dragEnter: function (node, data) {
                            // return ["before", "after"];
                            return true;
                        },
                        dragDrop: function (node, data) {
                            data.otherNode.moveTo(node, data.hitMode);
                        }
                    },
                    edit: {
                        triggerStart: ['f2', 'delete']
                    },
                    table: {
                        nodeColumnIdx: 0
                    },
                    gridnav: {
                        autofocusInput: false,
                        handleCursorKeys: true
                    },
                    createNode: function (event, data) {




                    },
                    renderColumns: function (event, data) {

                        const node = data.node;
                        const $TDs = $(node.tr).find('>td');

                        console.log(node.data);

                        const $Tokens = $TDs.eq(ENUM_Colunas.PERMISSOES).find('input');

                        if (!$Tokens[0].Token) {
                            Me.InitToken($Tokens);

                            if (node.data && node.data.Permissoes) {
                                $Tokens[0].Token.addItems(node.data.Permissoes.split(',').map((x, i) => { return { id: i, name: x } }, []));
                            }

                            $Tokens[0].Token.on('change', (e) => {
                                data.node.data.Permissoes = e.getItems().map(x => x.name).join(',');
                            });
                        }

                        //if (!$TokensEscopo[0].Token) {

                        //    let Subs = null;

                        //    if (window.Subsidiarias) {
                        //        Subs = window.Subsidiarias.map(x => {
                        //            return {
                        //                id: x.registroID,
                        //                name: x.nome
                        //            }
                        //        }, []);
                        //    }

                        //    Me.InitToken($TokensEscopo, Subs);

                        //    //if (node.data && node.data.Escopo) {
                        //    //    $TokensEscopo[0].Token.addItems(node.data.Escopo.map((x, i) => {
                        //    //        const Item = window.Subsidiarias.find(y => y.registroID === i);
                        //    //        if (Item) {
                        //    //            return { id: Item.registroID, name: Item.nome }
                        //    //        }

                        //    //        return null;
                        //    //    }, []));
                        //    //}

                        //    $TokensEscopo[0].Token.on('change', (e) => {
                        //        data.node.data.Escopo = e.getItems().map(x => x.id);
                        //    });

                        //}


                        const $CmbClasse = $TDs.eq(ENUM_Colunas.CLASSE_ACESSO).find('select').on('change', (e) => {
                            console.log(e.currentTarget.options[e.currentTarget.selectedIndex].value);
                            data.node.data.ClasseDeAcesso = parseInt(e.currentTarget.options[e.currentTarget.selectedIndex].value);
                        });
                        const CurClasse = data.node.data.ClasseDeAcesso ?? '0';

                        JSCore.Combos.SelecionarPeloValue($CmbClasse, CurClasse);

                        $TDs.eq(ENUM_Colunas.LINK).find('input').val(node.data.Link).on('change', (e) => { data.node.data.Link = e.currentTarget.value });
                        $TDs.eq(ENUM_Colunas.ICONE).find('input').val(node.data.Icone).on('change', (e) => { Me.TrocarIcone(e, data.node) });
                        $TDs.eq(ENUM_Colunas.INICIO_GRUPO).find('input').prop('checked', data.node.data.InicioDeGrupo).on('change', (e) => { data.node.data.InicioDeGrupo = e.currentTarget.checked });

                    },
                    icon: (event, data) => {

                        const node = data.node;

                        if (node.data.Icone) {
                            return node.data.Icone;
                        }

                        if (!node.parent.parent) {
                            return 'fa-solid fa-circle';
                        }



                        return null;
                    }

                })
                .on('nodeCommand', function (event, data) {
                    //// Custom event handler that is triggered by keydown-handler and
                    //// context menu:
                    //var refNode,
                    //    moveMode,
                    //    tree = $.ui.fancytree.getTree(this),
                    //    node = tree.getActiveNode();

                    //switch (data.cmd) {
                    //    case 'addChild':
                    //    case 'addSibling':
                    //    case 'indent':
                    //    case 'moveDown':
                    //    case 'moveUp':
                    //    case 'outdent':
                    //    case 'remove':
                    //    case 'rename':
                    //        tree.applyCommand(data.cmd, node);
                    //        break;
                    //    case 'cut':
                    //        CLIPBOARD = { mode: data.cmd, data: node };
                    //        break;
                    //    case 'copy':
                    //        CLIPBOARD = {
                    //            mode: data.cmd,
                    //            data: node.toDict(true, function (dict, node) {
                    //                delete dict.key;
                    //            }),
                    //        };
                    //        break;
                    //    case 'clear':
                    //        CLIPBOARD = null;
                    //        break;
                    //    case 'paste':
                    //        if (CLIPBOARD.mode === 'cut') {
                    //            // refNode = node.getPrevSibling();
                    //            CLIPBOARD.data.moveTo(node, 'child');
                    //            CLIPBOARD.data.setActive();
                    //        } else if (CLIPBOARD.mode === 'copy') {
                    //            node.addChildren(
                    //                CLIPBOARD.data
                    //            ).setActive();
                    //        }
                    //        break;
                    //    default:
                    //        alert('Unhandled command: ' + data.cmd);
                    //        return;
                    //}
                })
                .on('keydown', function (e) {
                    //var cmd = null;

                    console.log(e.type, $.ui.fancytree.eventToString(e));
                    //switch ($.ui.fancytree.eventToString(e)) {
                    //    case 'ctrl+shift+n':
                    //    case 'meta+shift+n': // mac: cmd+shift+n
                    //        cmd = 'addChild';
                    //        break;
                    //    case 'ctrl+c':
                    //    case 'meta+c': // mac
                    //        cmd = 'copy';
                    //        break;
                    //    case 'ctrl+v':
                    //    case 'meta+v': // mac
                    //        cmd = 'paste';
                    //        break;
                    //    case 'ctrl+x':
                    //    case 'meta+x': // mac
                    //        cmd = 'cut';
                    //        break;
                    //    case 'ctrl+n':
                    //    case 'meta+n': // mac
                    //        cmd = 'addSibling';
                    //        break;
                    //    case 'del':
                    //    case 'meta+backspace': // mac
                    //        cmd = 'remove';
                    //        break;
                    //    // case "f2":  // already triggered by ext-edit pluging
                    //    //   cmd = "rename";
                    //    //   break;
                    //    case 'ctrl+up':
                    //    case 'ctrl+shift+up': // mac
                    //        cmd = 'moveUp';
                    //        break;
                    //    case 'ctrl+down':
                    //    case 'ctrl+shift+down': // mac
                    //        cmd = 'moveDown';
                    //        break;
                    //    case 'ctrl+right':
                    //    case 'ctrl+shift+right': // mac
                    //        cmd = 'indent';
                    //        break;
                    //    case 'ctrl+left':
                    //    case 'ctrl+shift+left': // mac
                    //        cmd = 'outdent';
                    //}
                    //if (cmd) {
                    //    $(this).trigger('nodeCommand', { cmd: cmd });
                    //    return false;
                    //}

                });


        },
        InitToken: ($el, ItensSel) => {

            const Options = {
                el: $el[0],
                delimiters: [',', ';', '.']
            }

            if (ItensSel) {
                Options.items = ItensSel;
            }

            $el[0].Token = new window.Tokenfield(Options);


        },
        CriarMenu: (e) => {

            setTimeout(e.currentTarget.spin.stop, 150);

            const node = $.ui.fancytree.getTree('#TreeView').getActiveNode();
            if (!node) {

                JSCore.Popup.Toast.Alerta(' ', 'Selecione um menu');

                return;
            }
            node.editCreateNode(e.currentTarget.dataset.posicao, {
                id: JSCore.GUID(), title: 'Novo Menu', Link: null, Icone: null, Permissoes: null, InicioDeGrupo: false
            });
        },
        TrocarIcone: (e, Dados) => {

            const $TD = $('td', Dados.tr).eq(ENUM_Colunas.TITULO);

            if (e.currentTarget.value.trim().length > 0) {
                $('.fancytree-icon', $TD).hide();

                let $Icon = $('.icone', $TD);
                if ($Icon.length === 0) {
                    const I = document.createElement('i');
                    I.classList.add('icone');

                    $Icon = $(I);
                    $Icon.insertAfter($('.fancytree-icon', $TD));
                }

                $Icon[0].classList.value = `icone ${e.currentTarget.value} mx-2`;

            } else {

                $('.fancytree-icon', $TD).show();
                $('.icone', $TD).hide();

            }

            Dados.data.Icone = e.currentTarget.value;
        },
        ExportarMenu: (e) => {

            setTimeout(e.currentTarget.spin.stop, 150);
            const Root = $.ui.fancytree.getTree('#TreeView').rootNode;
            Me.DownloadObjectAsJson(Root.children.map(x => Me.CriarJsonNode(x)), 'Menu');
        },
        DownloadObjectAsJson: (exportObj, exportName) => {
            var dataStr = `data:text/json;charset=utf-8,${encodeURIComponent(JSON.stringify(exportObj))}`;
            var downloadAnchorNode = document.createElement('a');
            downloadAnchorNode.setAttribute('href', dataStr);
            downloadAnchorNode.setAttribute('download', exportName + '.json');
            document.body.appendChild(downloadAnchorNode); // required for firefox
            downloadAnchorNode.click();
            downloadAnchorNode.remove();
        },
        CriarJsonNode: (Node, Parent = null) => {

            const JNode = {
                subsids: Node.data.Escopo,
                caption: Node.title,
                icone: Node.data.Icone,
                iniciodegrupo: Node.data.InicioDeGrupo,
                link: Node.data.Link,
                classedeacesso: parseInt(Node.data.ClasseDeAcesso),
                permissoes: Node.data.Permissoes,
                id: Node.data.id
            }

            if (Node.children) {
                JNode.subMenus = Node.children.map(x => Me.CriarJsonNode(x, [JNode]));
            }

            if (Array.isArray(Parent)) {
                Parent.push(JNode);
            }

            return JNode;

        },
        IniciarImport: (e) => {

            setTimeout(e.currentTarget.spin.stop, 150);

            _ImportModal = JSCore.Popup.Modal.Show('#ModalUpload', false, () => {

                JSCore.Utils.LaddaBind('.js-btn-import');
                $('.js-btn-import').on('click', Me.Importar);

            });

        },
        Importar: (e) => {


            function AdaptarNode(o) {
                o.title = o.caption;
                o.Icone = o.icone;
                o.Link = o.link;
                o.Permissoes = o.permissoes;
                o.InicioDeGrupo = o.iniciodegrupo ?? false;
                o.ClasseDeAcesso = o.classedeacesso ?? 0;
                if (o.subMenus && o.subMenus.length > 0) {
                    o.children = o.subMenus.map(x => AdaptarNode(x));
                }
                return o;
            }

            //setTimeout(e.currentTarget.spin.stop, 150);

            if ($('#txtImportJson').val().trim().length === 0) {
                return;
            }

            let MenuData;
            try {
                MenuData = JSON.parse($('#txtImportJson').val());
                MenuData.forEach(x => {
                    x = AdaptarNode(x);
                    return x;
                });
            } catch (e) {
                JSCore.Popup.Toast.Erro('O Json informado não é válido.', 'Json Inválido');
                return;
            }



            const TV = $.ui.fancytree.getTree('#TreeView');
            TV.reload(MenuData);

            _ImportModal.Close();

        }
    }


    // Retorno de Objeto

    const _MenuMaker = {
        Init: Me.Init
    };


    if (AutoInit) {
        Me.Init();
    }

    return _MenuMaker;
}
JSCore.Pronto((JSCore, $) => {

    window.MenuMaker = new MenuMakerControl(JSCore, $);

});