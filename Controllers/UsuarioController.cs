using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CarStock.Models;
using CarStock.Repository;

namespace CarStock.Controllers;

public class UsuarioController : Controller
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioController(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }
    public IActionResult Index()
    {
        List<Usuario> usuarios = _usuarioRepository.BuscarTodos();
        return View(usuarios);
    }
    public IActionResult Criar()
    {
        return View();
    }
    public IActionResult Editar(int id)
    {
        Usuario usuario = _usuarioRepository.BuscarPorId(id);
        if (usuario == null) return RedirectToAction("Index");
        return View(usuario);
    }
    public IActionResult Deletar(int id)
    {
        Usuario usuario = _usuarioRepository.BuscarPorId(id);
        if (usuario == null) return RedirectToAction("Index");
        return View(usuario);
    }

    //[HttpPost]
    public IActionResult Apagar(int id)
    {
        try
        {
            bool apagado =  _usuarioRepository.Apagar(id);
            if (apagado)
            {
                TempData["MensagemSucesso"] = "Usuario apagado com sucesso";
            }
            else
            {
                TempData["MensagemErro"] = "Ops, não conseguimos apagar seu usuario";
            }
            return RedirectToAction("Index");
        }
        catch (System.Exception erro)
        {
            TempData["MensagemErro"] = $"Ops, não conseguimos apagar seu usuario, mais detalhes do erro: {erro.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Criar(Usuario usuario)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _usuarioRepository.Adicionar(usuario);
                TempData["MensagemSucesso"] = "Usuario cadastrado com sucesso";
                return RedirectToAction("Index");
            }
            return View(usuario);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos cadastrar seu usuario, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }

    [HttpPost]
        public IActionResult Alterar(Usuario usuario)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _usuarioRepository.Adicionar(usuario);
                TempData["MensagemSucesso"] = "Usuario alterado com sucesso";
                return RedirectToAction("Index");
            }
            return View("Editar", usuario);
        }
        catch (Exception erro)
        {
                TempData["MensagemErro"] = $"Ops, não conseguimos atualizar seu usuario, tente novamente. Detalhes do erro: {erro.Message}";
                return RedirectToAction("Index");
        }

    }
    
}