using Microsoft.AspNetCore.Mvc;

namespace BookApp.Controllers
{
    public abstract class BaseTraceController : Controller
    {
        protected void SetupTraceInfo ()
        {
            ViewData["TraceIndent"] = HttpContext.TraceIdentifier;
        }
    }
}
