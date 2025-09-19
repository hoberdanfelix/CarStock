using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CarStock.Models;
using CarStock.Repository;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarStock.Controllers;

public class VeiculoController : Controller
{
    private readonly IVeiculoRepository _veiculoRepository;
    private readonly IFabricanteRepository _fabricanteRepository;

    public VeiculoController(IVeiculoRepository veiculoRepository, IFabricanteRepository fabricanteRepository)
    {
        _veiculoRepository = veiculoRepository;
        _fabricanteRepository = fabricanteRepository;
    }

    public IActionResult Index()
    {
        List<Veiculo> veiculos = _veiculoRepository.BuscarTodos();
        return View(veiculos);
    }

    public IActionResult Criar()
    {
        CarregarViewBags();
        return View();
    }

    public IActionResult Editar(int id)
    {
        CarregarViewBags();

        Veiculo veiculo = _veiculoRepository.BuscarPorId(id);
        if (veiculo == null) return RedirectToAction("Index");
        return View(veiculo);
    }

    public IActionResult Deletar(int id)
    {
        Veiculo veiculo = _veiculoRepository.BuscarPorId(id);
        if (veiculo == null) return RedirectToAction("Index");
        return View(veiculo);
    }

    //[HttpPost]
    public IActionResult Apagar(int id)
    {
        try
        {
            bool apagado = _veiculoRepository.Apagar(id);
            if (apagado)
            {
                TempData["MensagemSucesso"] = "Veiculo apagado com sucesso";
            }
            else
            {
                TempData["MensagemErro"] = "Ops, não conseguimos apagar seu veiculo";
            }
            return RedirectToAction("Index");
        }
        catch (System.Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos apagar seu veiculo, mais detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Criar(Veiculo veiculo)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _veiculoRepository.Adicionar(veiculo);
                TempData["MensagemSucesso"] = "Veiculo cadastrado com sucesso";
                return RedirectToAction("Index");
            }

            CarregarViewBags();
            return View(veiculo);
        }
        catch (Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar seu veiculo, tente novamente. Detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Alterar(Veiculo veiculo)
    {
        try
        {
            if (ModelState.IsValid)
            {
                // **CORRIGIDO:** Chamando o método de atualização do repositório
                _veiculoRepository.Atualizar(veiculo);
                TempData["MensagemSucesso"] = "Veiculo alterado com sucesso";
                return RedirectToAction("Index");
            }

            CarregarViewBags();
            return View("Editar", veiculo);
        }
        catch (Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos atualizar seu veiculo, tente novamente. Detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }
        private void CarregarViewBags()
    {
        ViewBag.Fabricantes = new SelectList(
            _fabricanteRepository.BuscarTodos(),
            "FabricanteID", "Nome");
    }
}