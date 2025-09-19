using CarStock.Models;

namespace CarStock.Repository
{
    public interface IConcessionariaRepository
    {
        Concessionaria BuscarPorId(int id);
        List<Concessionaria> BuscarTodos();
        Concessionaria Adicionar(Concessionaria concessionaria);
        Concessionaria Atualizar(Concessionaria concessionaria);
        bool Apagar(int id);
    }
}