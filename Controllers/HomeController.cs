using Microsoft.AspNetCore.Mvc;
using CarStock.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;

namespace CarStock.Controllers
{
    public class HomeController : Controller
    {
        private readonly BancoContext _context;

        public HomeController(BancoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioID") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var vendasMensais = _context.Vendas
                                        .Include(v => v.Veiculo)
                                        .Where(v => v.DataVenda.Year == DateTime.Now.Year)
                                        .GroupBy(v => v.DataVenda.Month)
                                        .Select(g => new
                                        {
                                            Mes = g.Key,
                                            Quantidade = g.Count()
                                        })
                                        .OrderBy(g => g.Mes)
                                        .ToList();

            var vendasPorTipo = _context.Vendas
                                        .Include(v => v.Veiculo)
                                        .GroupBy(v => v.Veiculo.TipoVeiculo)
                                        .Select(g => new
                                        {
                                            TipoVeiculo = g.Key.ToString(),
                                            Quantidade = g.Count()
                                        })
                                        .ToList();

            ViewBag.VendasMensais = vendasMensais;
            ViewBag.VendasPorTipo = vendasPorTipo;
            ViewBag.TotalVeiculos = _context.Veiculos.Count();
            ViewBag.TotalClientes = _context.Clientes.Count();
            ViewBag.TotalConcessionarias = _context.Concessionarias.Count();
            ViewBag.TotalUsuarios = _context.Usuarios.Count();
            ViewBag.TotalVendas = _context.Vendas.Count();

            return View();
        }
    }
}