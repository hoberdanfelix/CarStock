using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CarStock.Models;
using CarStock.Repository;

namespace CarStock.Controllers;

public class FabricanteController(IFabricanteRepository fabricanteRepository) : Controller
{
    private readonly IFabricanteRepository  _fabricanteRepository = fabricanteRepository;

    public IActionResult Index()
    {
        List<Fabricante> fabricantes = _fabricanteRepository.BuscarTodos();
        return View(fabricantes);
    }
    public IActionResult Criar()
    {
        return View();
    }
    public IActionResult Editar(int id)
    {
        Fabricante Fabricante = _fabricanteRepository.BuscarPorId(id);
        if (Fabricante == null) return RedirectToAction("Index");
        return View(Fabricante);
    }
    public IActionResult Deletar(int id)
    {
        Fabricante Fabricante = _fabricanteRepository.BuscarPorId(id);
        if (Fabricante == null) return RedirectToAction("Index");
        return View(Fabricante);
    }

    //[HttpPost]
    public IActionResult Apagar(int id)
    {
        try
        {
            bool apagado =  _fabricanteRepository.Apagar(id);
            if (apagado)
            {
                TempData["MensagemSucesso"] = "Fabricante apagado com sucesso";
            }
            else
            {
                TempData["MensagemErro"] = "Ops, não conseguimos apagar o Fabricante";
            }
            return RedirectToAction("Index");
        }
        catch (System.Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos apagar o Fabricante, mais detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Criar(Fabricante Fabricante)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _fabricanteRepository.Adicionar(Fabricante);
                TempData["MensagemSucesso"] = "Fabricante cadastrado com sucesso";
                return RedirectToAction("Index");
            }
            return View(Fabricante);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar o Fabricante, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }

    [HttpPost]
        public IActionResult Alterar(Fabricante Fabricante)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _fabricanteRepository.Atualizar(Fabricante);
                TempData["MensagemSucesso"] = "Fabricante alterado com sucesso";
                return RedirectToAction("Index");
            }
            return View("Editar", Fabricante);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos atualizar o Fabricante, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }
    
}
