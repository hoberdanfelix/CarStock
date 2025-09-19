using CarStock.Models;

namespace CarStock.Repository
{
    public interface IClienteRepository
    {
        Cliente BuscarPorId(int id);
        List<Cliente> BuscarTodos();
        Cliente Adicionar(Cliente cliente);
        Cliente Atualizar(Cliente cliente);
        bool Apagar(int id);
    }
}