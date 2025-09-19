using CarStock.Models;

namespace CarStock.Repository
{
    public interface IUsuarioRepository
    {
        Usuario BuscarPorId(int id);
        List<Usuario> BuscarTodos();
        Usuario Adicionar(Usuario usuario);
        Usuario Atualizar(Usuario usuario);
        bool Apagar(int id);
    }
}