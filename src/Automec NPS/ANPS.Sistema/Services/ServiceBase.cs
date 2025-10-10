using ANPS.Data;
using ANPS.Lib.Loggers;
using Serilog;

namespace ANPS.Sistema.Services;

public abstract class ServiceBase
{
    public Sistema Sistema { get; }


    protected ServiceBase(Sistema Sistema)
    {
        this.Sistema = Sistema;
        this.Log = Sistema.Logger.CriarContexto(this.GetType());
        this.DServices = Sistema.DataServices;
    }

    internal DataServices DServices { get; }

    protected ILogger Log { get; }
}