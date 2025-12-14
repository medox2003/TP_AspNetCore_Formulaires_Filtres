using Microsoft.AspNetCore.Mvc.Filters;

namespace TP_AspNetCore_Formulaires_Filtres.Filters
{
    public class ThemeFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            var response = context.HttpContext.Response;

            if (request.Cookies.TryGetValue("theme", out var theme))
            {
                context.HttpContext.Items["Theme"] = theme;
            }
            else
            {
                context.HttpContext.Items["Theme"] = "light";
                response.Cookies.Append("theme", "light",
                    new CookieOptions { Expires = DateTimeOffset.Now.AddDays(30) });
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}