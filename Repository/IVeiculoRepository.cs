using CarStock.Models;

namespace CarStock.Repository
{
    public interface IVeiculoRepository
    {
        Veiculo BuscarPorId(int id);
        List<Veiculo> BuscarTodos();
        Veiculo Adicionar(Veiculo veiculo);
        Veiculo Atualizar(Veiculo veiculo);
        bool Apagar(int id);
    }
}