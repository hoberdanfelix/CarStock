using CarStock.Data;
using CarStock.Models;
using CarStock.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CarStock.Controllers
{
    public class LoginController : Controller
    {
        private readonly BancoContext _context;

        public LoginController(BancoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoginViewModel login)
        {
            if (!ModelState.IsValid)
                return View(login);

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == login.Email && u.Senha == login.Senha);

            if (usuario == null)
            {
                TempData["MensagemErro"] = "Usuário ou senha inválidos!";
                return View(login);
            }

            // Grava sessão
            HttpContext.Session.SetInt32("UsuarioID", usuario.UsuarioID);
            HttpContext.Session.SetString("NomeUsuario", usuario.NomeUsuario);
            HttpContext.Session.SetString("NivelAcesso", usuario.NivelAcesso.ToString());

            // Redireciona por nível de acesso
            return usuario.NivelAcesso switch
            {
                NivelAcesso.Administrador => RedirectToAction("Index", "Home"),
                NivelAcesso.Gerente => RedirectToAction("Index", "Home"),
                NivelAcesso.Vendedor => RedirectToAction("Index", "Home"),
                _ => RedirectToAction("Index", "Home"),
            };
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
