using CarStock.Models;

namespace CarStock.Repository
{
    public interface IFabricanteRepository
    {
        Fabricante BuscarPorId(int id);
        List<Fabricante> BuscarTodos();
        Fabricante Adicionar(Fabricante fabricante);
        Fabricante Atualizar(Fabricante fabricante);
        bool Apagar(int id);
    }
}