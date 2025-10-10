using ANPS.Data;
using ANPS.Lib.Bases;
using ANPS.Lib.Helpers;
using ANPS.Lib.Loggers;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Sistema.ProcDirectors;

internal interface IDirectorProcessadorBase<R>

{
    RetornoDeOperacao<R> ObterResultado();
    Task<RetornoDeOperacao<R>> ObterResultadoAsync();
}

public abstract class DirectorProcessadorBase<T, R> : IDirectorProcessadorBase<R> where T : SkeletonBase
{
    private readonly List<BDTransContole> _TransList = [];
    private readonly HashSet<string> _ExecNomes = [];

    protected DirectorProcessadorBase(Sistema Sistema, T Skeleton)
    {
        this.Sistema = Sistema;
        this.Log = Sistema.Logger.CriarContexto(this.GetType().Name);
        this.DServices = Sistema.DataServices;
        this.Skeleton = Skeleton;

    }

    public void Transacionar()
    {
        var Trans = DServices.IniciarTransacao();
        if (Trans.OriginalControl.ControladorPrimario) _TransList.Add(Trans);
    }

    public RetornoDeOperacao<R> ObterResultado()
    {
        if (!Skeleton.EhValido)
        {
            Log.Error(Skeleton.Erro, "Ocorreu um erro obtendo o resultado do processador");
            FinalizarTransacoes(false);

            return new RetornoDeOperacao<R>(Skeleton.Erro);
        }

        var Ret = ObterResultadoInterno();
        FinalizarTransacoes(Ret.Sucesso);

        return Ret;
    }

    private void FinalizarTransacoes(bool Confirmar)
    {
        foreach (BDTransContole Trans in _TransList)
        {
            DServices.FinalizarTransacao(Trans, Confirmar);
        }
    }

    public async Task<RetornoDeOperacao<R>> ObterResultadoAsync()
    {
        if (!Skeleton.EhValido)
        {
            Log.Error(Skeleton.Erro, "Ocorreu um erro obtendo o resultado do processador");
            return new RetornoDeOperacao<R>(Skeleton.Erro);
        }

        var Ret = await ObterResultadoInternoAsync();

        foreach (BDTransContole Trans in _TransList)
        {
            DServices.FinalizarTransacao(Trans, Ret.Sucesso);
        }

        return Ret;
    }

    protected void SetExec(string FuncNome)
    {
        _ExecNomes.Add(FuncNome);
    }

    protected void CheckExec(string FuncNome)
    {
        if (!_ExecNomes.Contains(FuncNome))
        {
            throw new InvalidOperationException($"O método {FuncNome} deve ser executado antes do método atual");
        }
    }

    protected abstract RetornoDeOperacao<R> ObterResultadoInterno();
    protected virtual Task<RetornoDeOperacao<R>> ObterResultadoInternoAsync() => throw new NotImplementedException("O método deve ser implementado como override na classe derivada");


    protected T Skeleton { get; }
    protected DataServices DServices { get; }
    protected Sistema Sistema { get; }
    protected ILogger Log { get; }

    protected void SetErro(Exception Exception, string LogMensagem = null, params object[] LogPropertyesVal)
    {
        if (!Skeleton.EhValido) return;
        Skeleton.Erro = Log.ToErrorException(Exception, LogMensagem, LogPropertyesVal);
    }
    protected void SetErro(string LogExMensagem, params object[] LogPropertyesVal)
    {
        this.SetErro(new InvalidOperationException(SerilogTemplateFormatter.Render(LogExMensagem, LogPropertyesVal)), LogExMensagem, LogPropertyesVal);
    }
    protected void SetErro(string LogExMensagem, Exception OriginalException = null, params object[] LogPropertyesVal)
    {
        this.SetErro(new InvalidOperationException(SerilogTemplateFormatter.Render(LogExMensagem, LogPropertyesVal), OriginalException), LogExMensagem, LogPropertyesVal);
    }

}