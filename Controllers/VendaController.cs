using Microsoft.AspNetCore.Mvc;
using CarStock.Models;
using CarStock.Repository;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarStock.Controllers;

public class VendaController : Controller
{
    private readonly IVendaRepository _vendaRepository;
    private readonly IVeiculoRepository _veiculoRepository;
    private readonly IConcessionariaRepository _concessionariaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public VendaController(
        IVendaRepository vendaRepository,
        IVeiculoRepository veiculoRepository,
        IConcessionariaRepository concessionariaRepository,
        IClienteRepository clienteRepository,
        IUsuarioRepository usuarioRepository)
    {
        _vendaRepository = vendaRepository;
        _veiculoRepository = veiculoRepository;
        _concessionariaRepository = concessionariaRepository;
        _clienteRepository = clienteRepository;
        _usuarioRepository = usuarioRepository;
    }

    public IActionResult Index()
    {
        List<Venda> vendas = _vendaRepository.BuscarTodos();
        return View(vendas);
    }

    public IActionResult Criar()
    {
        CarregarViewBags();
        return View();
    }

    [HttpPost]
    public IActionResult Criar(Venda venda)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _vendaRepository.Adicionar(venda);
                TempData["MensagemSucesso"] = "Venda cadastrada com sucesso";
                return RedirectToAction("Index");
            }

            CarregarViewBags();
            return View(venda);
        }
        catch (Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar sua venda. Detalhes: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    public IActionResult Editar(int id)
    {
        Venda venda = _vendaRepository.BuscarPorId(id);
        if (venda == null) return RedirectToAction("Index");

        CarregarViewBags();
        return View(venda);
    }

    [HttpPost]
    public IActionResult Alterar(Venda venda)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _vendaRepository.Atualizar(venda);
                TempData["MensagemSucesso"] = "Venda alterada com sucesso";
                return RedirectToAction("Index");
            }

            CarregarViewBags();
            return View("Editar", venda);
        }
        catch (Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos atualizar sua venda. Detalhes: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    public IActionResult Deletar(int id)
    {
        Venda venda = _vendaRepository.BuscarPorId(id);
        if (venda == null) return RedirectToAction("Index");
        return View(venda);
    }

    public IActionResult Apagar(int id)
    {
        try
        {
            bool apagado = _vendaRepository.Apagar(id);
            TempData["MensagemSucesso"] = apagado
                ? "Venda apagada com sucesso"
                : "Ops, não conseguimos apagar a venda";
        }
        catch (Exception erro)
        {
            TempData["MensagemErro"] = $"Erro ao apagar venda: {erro.Message}";
        }

        return RedirectToAction("Index");
    }

    // Método central para carregar os ViewBags
    private void CarregarViewBags()
    {
        ViewBag.Veiculos = new SelectList(
            _veiculoRepository.BuscarTodos(),
            "VeiculoID", "Modelo");

        ViewBag.Concessionarias = new SelectList(
            _concessionariaRepository.BuscarTodos(),
            "ConcessionariaID", "Nome");

        ViewBag.Clientes = new SelectList(
            _clienteRepository.BuscarTodos(),
            "ClienteID", "Nome");

        ViewBag.Usuarios = new SelectList(
            _usuarioRepository.BuscarTodos(),
            "UsuarioID", "NomeUsuario");
    }
}
