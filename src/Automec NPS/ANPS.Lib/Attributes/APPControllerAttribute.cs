using ANPS.Lib.Bases;
using ANPS.Lib.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ANPS.Lib.Attributes
{
    public class APPControllerAttribute : Attribute, IAsyncActionFilter
    {
        #region Implementation of IAsyncActionFilter

        public Task OnActionExecutionAsync(ActionExecutingContext Context, ActionExecutionDelegate Next)
        {
            if (Context.Controller is not APPControllerBase APPCnt) throw new InvalidOperationException($"O attributo '{nameof(APPControllerAttribute)}' só pode ser atribuído a um controller derivado do tipo '{nameof(APPControllerBase)}'.");

            APPCnt.CurRequestPath = Context.HttpContext.Request.Path;
            APPCnt.CurTrackID = ContextsHelper.ObterTrackID(Context.HttpContext);

            return Next();
        }

        #endregion
    }

}
