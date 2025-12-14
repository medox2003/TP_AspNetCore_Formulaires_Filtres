using Microsoft.AspNetCore.Mvc.Filters;

namespace TP_AspNetCore_Formulaires_Filtres.Filters
{
    public class LoggingFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var userLogin = context.HttpContext.Session.GetString("Username") ?? "Anonymous";
            var controllerName = context.Controller?.GetType().Name.Replace("Controller", "") ?? "Unknown";
            var actionName = context.ActionDescriptor.RouteValues["action"] ?? "Unknown";

            var logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {userLogin} - {controllerName} - {actionName}";

            var logPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logs", "actions.log");
            File.AppendAllText(logPath, logMessage + Environment.NewLine);
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}