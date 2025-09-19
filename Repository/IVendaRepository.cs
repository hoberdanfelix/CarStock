using CarStock.Models;

namespace CarStock.Repository
{
    public interface IVendaRepository
    {
        Venda BuscarPorId(int id);
        List<Venda> BuscarTodos();
        Venda Adicionar(Venda venda);
        Venda Atualizar(Venda venda);
        bool Apagar(int id);
    }
}