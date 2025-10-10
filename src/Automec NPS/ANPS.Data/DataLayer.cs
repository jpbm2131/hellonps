using ANPS.Lib.Loggers;
using ANPS.Shared.Conectores;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;
using Pnukee.Framework.Net.Data.DataSavers;
using Serilog;

namespace ANPS.Data
{
    public abstract class DataLayer
    {
        protected DataLayer(Conectores Conectores, ILogger Logger)
        {
            this.Log = Logger.CriarContexto(this.GetType());
            this.BDConector = Conectores.BDConector;
        }

        protected BDConector BDConector { get; }
        protected ILogger Log { get; }

        protected SQLSelectBuilder SQLBuilder => new(new PostgreSQLSQLSelectBuilderDirector());

        protected async Task<RetornoDeOperacao<T>> Salvar<T>(SaverSet<T> SaverSet) where T : class, IObjetoIndexado
        {
            var SaverDirector = new PgSaverDirector(BDConector);
            var Saver = new Saver(SaverDirector);

            var Ret = await Saver.SalvarAsync(SaverSet);
            if (!Ret) this.Log.AddVar("Objeto", SaverSet.OrigemDeDados).ToError(Ret.Exception, "Ocorreu um erro salvando um objeto.");

            return Ret;
        }

        protected Task<RetornoDeOperacao<T[]>> SalvarLista<T>(T[] Lista, Func<T, SaverSet<T>> ItemSaverSet) where T : class, IObjetoIndexado
        {
            var SaverDirector = new PgSaverDirector(BDConector);
            var Saver = new Saver(SaverDirector);

            return Saver.SalvarListaAsync(Lista, ItemSaverSet);
        }
    }

}
