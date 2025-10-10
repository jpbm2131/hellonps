using Microsoft.AspNetCore.Mvc.Filters;

namespace ANPS.Lib.Filters;

public class ControllerFinalizatorFilter : IActionFilter, IResultFilter
{
    #region Implementation of IActionFilter

    public void OnActionExecuting(ActionExecutingContext Context)
    {
    }

    public void OnActionExecuted(ActionExecutedContext Context)
    {

    }

    #endregion

    #region Implementation of IResultFilter

    public void OnResultExecuting(ResultExecutingContext Context)
    {

    }

    public void OnResultExecuted(ResultExecutedContext Context)
    {
        var Controller = Context.Controller as IControllerFinalizavel;
        Controller?.Finalizar();
    }

    #endregion
}

public interface IControllerFinalizavel
{
    public void Finalizar();
}