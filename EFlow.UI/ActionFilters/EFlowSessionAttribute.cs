using EFlow.Domain.Definations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using EFlow.Core.Extension;

namespace EFlow.UI.ActionFilters
{
    public class EFlowSessionAttribute : Microsoft.AspNetCore.Mvc.Filters.ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var eaAuth = context.HttpContext.Session.GetAuth();
            if (eaAuth == null || !eaAuth.IsVerified)
            {
                context.Result = new RedirectToActionResult("Index", "Home", null);
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
