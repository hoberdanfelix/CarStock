using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CarStock.Models;
using CarStock.Repository;

namespace CarStock.Controllers;

public class ClienteController : Controller
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteController(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }
    public IActionResult Index()
    {
        List<Cliente> clientes = _clienteRepository.BuscarTodos();
        return View(clientes);
    }
    public IActionResult Criar()
    {
        return View();
    }
    public IActionResult Editar(int id)
    {
        Cliente cliente = _clienteRepository.BuscarPorId(id);
        if (cliente == null) return RedirectToAction("Index");
        return View(cliente);
    }
    public IActionResult Deletar(int id)
    {
        Cliente cliente = _clienteRepository.BuscarPorId(id);
        if (cliente == null) return RedirectToAction("Index");
        return View(cliente);
    }

    
    public IActionResult Apagar(int id)
    {
        try
        {
            bool apagado =  _clienteRepository.Apagar(id);
            if (apagado)
            {
                TempData["MensagemSucesso"] = "Cliente apagado com sucesso";
            }
            else
            {
                TempData["MensagemErro"] = "Ops, não conseguimos apagar seu cliente";
            }
            return RedirectToAction("Index");
        }
        catch (System.Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos apagar seu cliente, mais detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Criar(Cliente cliente)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _clienteRepository.Adicionar(cliente);
                TempData["MensagemSucesso"] = "Cliente cadastrado com sucesso";
                return RedirectToAction("Index");
            }
            return View(cliente);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar seu cliente, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }

    [HttpPost]
        public IActionResult Alterar(Cliente cliente)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _clienteRepository.Adicionar(cliente);
                TempData["MensagemSucesso"] = "Cliente alterado com sucesso";
                return RedirectToAction("Index");
            }
            return View("Editar", cliente);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos atualizar seu cliente, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }
    
}