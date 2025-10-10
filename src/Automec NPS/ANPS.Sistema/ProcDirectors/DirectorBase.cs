using ANPS.Data;
using ANPS.Lib.Loggers;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Sistema.ProcDirectors;

internal abstract class DirectorBase<TP, TR> where TP : IDirectorProcessadorBase<TR>
{
    private TP _Proc;


    protected DirectorBase(Sistema Sistema)
    {
        this.Sistema = Sistema;
        Log = Sistema.Logger.CriarContexto(GetType().Name);
        DServices = Sistema.DataServices;

    }

    protected DataServices DServices { get; }
    protected Sistema Sistema { get; }
    protected ILogger Log { get; }

    protected TP Proc
    {
        get
        {
            return _Proc ??= InstanciarProcessador();
        }
    }

    protected abstract TP InstanciarProcessador();

    protected Task<RetornoDeOperacao<TR>> ProcessarInterno()
    {
        try
        {
            _Proc = default;
            return Execute();
        } catch (Exception Ex)
        {
            return Task.FromResult(new RetornoDeOperacao<TR>(Log.ToErrorException(new InvalidOperationException("Ocorreu um erro no processamento da operação via director", Ex))));
        }
    }

    protected abstract Task<RetornoDeOperacao<TR>> Execute();


}

