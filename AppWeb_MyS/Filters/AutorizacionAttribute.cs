using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppWeb_MyS_Grupo5.Filters
{
    public class AutorizacionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
          
            var controller = context.ActionDescriptor.RouteValues["controller"];
            var action = context.ActionDescriptor.RouteValues["action"];

            if (controller == "Login" && action == "Index")
            {

                // Permitimos siempre el login sin autorizaicon

                base.OnActionExecuting(context);
                return; 
            }

            // Revisamos si hay usuario en sesion, logueados
            var usuarioSesion = context.HttpContext.Session.GetString("UsuarioSesion");

            if (string.IsNullOrEmpty(usuarioSesion))
            {
                // Redirige al login si no hay usuario
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
