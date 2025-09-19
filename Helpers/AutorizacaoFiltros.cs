using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CarStock.Helpers
{
    public class AutorizacaoFiltro : ActionFilterAttribute
    {
        private readonly string _nivelNecessario;

        public AutorizacaoFiltro(string nivelNecessario)
        {
            _nivelNecessario = nivelNecessario;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var nivel = context.HttpContext.Session.GetString("NivelAcesso");

            if (nivel == null || (nivel != _nivelNecessario && _nivelNecessario != ""))
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
