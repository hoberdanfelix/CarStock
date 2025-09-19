using CarStock.Data;
using CarStock.Models;

namespace CarStock.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly BancoContext _bancoContext;

        public UsuarioRepository(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }
        public Usuario BuscarPorId(int id)
        {
            return _bancoContext.Usuarios.FirstOrDefault(x => x.UsuarioID == id);
        }
        public List<Usuario> BuscarTodos()
        {
            return _bancoContext.Usuarios.ToList();
        }   
        public Usuario Adicionar(Usuario usuarios)
        {
            _bancoContext.Usuarios.Add(usuarios);
            _bancoContext.SaveChanges();
            return usuarios;
        }

        public Usuario Atualizar(Usuario usuarios)
        {
            Usuario usuarioDB = BuscarPorId(usuarios.UsuarioID);
            if (usuarioDB == null) throw new Exception("Houve um erro na atualização do usuarios!");
            usuarioDB.NomeUsuario = usuarios.NomeUsuario;
            usuarioDB.Senha = usuarios.Senha;
            usuarioDB.Email = usuarios.Email;
            usuarioDB.NivelAcesso = usuarios.NivelAcesso;
            _bancoContext.Usuarios.Update(usuarioDB);
            _bancoContext.SaveChanges();
            return usuarioDB;
        }

        public bool Apagar(int id)
        {
            Usuario usuarioDB = BuscarPorId(id);
            if (usuarioDB == null) throw new Exception("Houve um erro ao apagar usuarios!");
            _bancoContext.Usuarios.Remove(usuarioDB);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}