const LocalDB = function (JSCore, $) {

    let _Connection;

    const Me = {
        Init: () => {

            Me.AbrirBanco();
            Me.BindEvents();

        },

        BindEvents: () => { },
        AbrirBanco: () => {

            _Connection = new JsStore.Connection(new Worker('/assets/scripts/dependencias/JSStore/jsstore.worker.js'));

            var dbName = 'Confiometro';

            var DataBase = {
                name: dbName,
                tables: Me.CriarTabelas()
            }

            const isDbCreated = _Connection.initDb(DataBase);

            const Eventos = _LocalDB.Eventos || {};
            let CallBack = Eventos.BancoConectado;
            if (!CallBack || typeof (CallBack) !== 'function') {
                CallBack = () => { };
            }

            if (isDbCreated === true) {
                CallBack('Criado');
            }
            else {
                CallBack('Aberto');
            }

        },
        CriarTabelas: () => {

            const tblNotas = {
                name: 'Notas',
                columns: {
                    PreSeloID: { notNull: true, dataType: 'number', primaryKey: true },
                    Nota: { notNull: true, dataType: 'string' }
                }
            };

            const tblTags = {
                name: 'Tags',
                columns: {
                    PreSeloID: { notNull: true, dataType: 'number', primaryKey: true },
                    TagIDs: { notNull: true, dataType: 'array' }
                }
            };
            return [tblNotas, tblTags];

        },
        InserirOuAtualizarData: async (Tabela, Objeto) => {

            var NumInserted = await _Connection.insert({
                into: Tabela,
                upsert: true,
                values: [Objeto]
            });

            console.log('Inseridos', NumInserted);
        },
        ObterData: async (Tabela, KeyFieldName, Key) => {

            const Where = {};
            Where[KeyFieldName] = Key;

            const results = await _Connection.select({
                from: Tabela,
                where: Where
            });

            return results;
        }
    };

    // Retorno de Objeto

    const _LocalDB = {
        Init: Me.Init,
        CriarTabela: Me.CriarTabela,
        Eventos: {
            BancoConectado: null
        },
        InserirOuAtualizarData: Me.InserirOuAtualizarData,
        ObterData: Me.ObterData
    };

    //Object.defineProperties(_LocalDB,
    //    {
    //        'Prop1': {
    //            get: () => {
    //                return x;
    //            }
    //        },
    //        'Prop2': {
    //            get: () => {
    //                return y;
    //            },
    //            set: (value) => { }
    //        }
    //    });

    return _LocalDB;
}