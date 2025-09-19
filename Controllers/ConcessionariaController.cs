using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CarStock.Models;
using CarStock.Repository;

namespace CarStock.Controllers;

public class ConcessionariaController(IConcessionariaRepository concessionariaRepository) : Controller
{
    private readonly IConcessionariaRepository _concessionariaRepository = concessionariaRepository;

    public IActionResult Index()
    {
        List<Concessionaria> concessionarias = _concessionariaRepository.BuscarTodos();
        return View(concessionarias);
    }
    public IActionResult Criar()
    {
        return View();
    }
    public IActionResult Editar(int id)
    {
        Concessionaria Concessionaria = _concessionariaRepository.BuscarPorId(id);
        if (Concessionaria == null) return RedirectToAction("Index");
        return View(Concessionaria);
    }
    public IActionResult Deletar(int id)
    {
        Concessionaria Concessionaria = _concessionariaRepository.BuscarPorId(id);
        if (Concessionaria == null) return RedirectToAction("Index");
        return View(Concessionaria);
    }

    
    public IActionResult Apagar(int id)
    {
        try
        {
            bool apagado =  _concessionariaRepository.Apagar(id);
            if (apagado)
            {
                TempData["MensagemSucesso"] = "Concessionaria apagada com sucesso";
            }
            else
            {
                TempData["MensagemErro"] = "Ops, não conseguimos apagar seu Concessionaria";
            }
            return RedirectToAction("Index");
        }
        catch (System.Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos apagar seu Concessionaria, mais detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Criar(Concessionaria Concessionaria)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _concessionariaRepository.Adicionar(Concessionaria);
                TempData["MensagemSucesso"] = "Concessionaria cadastrada com sucesso";
                return RedirectToAction("Index");
            }
            return View(Concessionaria);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar a Concessionaria, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }

    [HttpPost]
        public IActionResult Alterar(Concessionaria Concessionaria)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _concessionariaRepository.Atualizar(Concessionaria);
                TempData["MensagemSucesso"] = "Concessionaria alterada com sucesso";
                return RedirectToAction("Index");
            }
            return View("Editar", Concessionaria);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos atualizar a Concessionaria, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }
    
}
