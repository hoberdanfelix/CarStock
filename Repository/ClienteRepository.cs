using CarStock.Data;
using CarStock.Models;

namespace CarStock.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly BancoContext _bancoContext;

        public ClienteRepository(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }
        public Cliente BuscarPorId(int id)
        {
            return _bancoContext.Clientes.FirstOrDefault(x => x.ClienteID == id);
        }
        public List<Cliente> BuscarTodos()
        {
            return _bancoContext.Clientes.ToList();
        }   
        public Cliente Adicionar(Cliente cliente)
        {
            _bancoContext.Clientes.Add(cliente);
            _bancoContext.SaveChanges();
            return cliente;
        }

        public Cliente Atualizar(Cliente cliente)
        {
            Cliente clienteDB = BuscarPorId(cliente.ClienteID);
            if (clienteDB == null) throw new Exception("Houve um erro na atualização do cliente!");
            clienteDB.Nome = cliente.Nome;
            clienteDB.CPF = cliente.CPF;
            clienteDB.Telefone = cliente.Telefone;
            _bancoContext.Clientes.Update(clienteDB);
            _bancoContext.SaveChanges();
            return clienteDB;
        }

        public bool Apagar(int id)
        {
            Cliente clienteDB = BuscarPorId(id);
            if (clienteDB == null) throw new Exception("Houve um erro ao apagar cliente!");
            _bancoContext.Clientes.Remove(clienteDB);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}