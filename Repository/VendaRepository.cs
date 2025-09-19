using CarStock.Data;
using CarStock.Models;
using Microsoft.EntityFrameworkCore;

namespace CarStock.Repository
{
    public class VendaRepository : IVendaRepository
    {
        private readonly BancoContext _bancoContext;

        public VendaRepository(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public Venda BuscarPorId(int id)
        {
            return _bancoContext.Vendas
                .Include(v => v.Veiculo)
                .Include(v => v.Concessionaria)
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .FirstOrDefault(x => x.VendaID == id);
        }

        public List<Venda> BuscarTodos()
        {
            return _bancoContext.Vendas
                .Include(v => v.Veiculo)
                .Include(v => v.Concessionaria)
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .ToList();
        }

        public Venda Adicionar(Venda venda)
        {
            // Gera protocolo automático se não vier preenchido
            if (string.IsNullOrEmpty(venda.ProtocoloVenda))
                venda.ProtocoloVenda = $"VENDA-{Guid.NewGuid().ToString().Substring(0,8).ToUpper()}";

            _bancoContext.Vendas.Add(venda);
            _bancoContext.SaveChanges();
            return venda;
        }

        public Venda Atualizar(Venda venda)
        {
            Venda vendaDB = BuscarPorId(venda.VendaID);
            if (vendaDB == null) throw new Exception("Houve um erro na atualização da venda!");

            vendaDB.DataVenda = venda.DataVenda;
            vendaDB.PrecoVenda = venda.PrecoVenda;
            vendaDB.ProtocoloVenda = venda.ProtocoloVenda;
            vendaDB.VeiculoID = venda.VeiculoID;
            vendaDB.ConcessionariaID = venda.ConcessionariaID;
            vendaDB.ClienteID = venda.ClienteID;
            vendaDB.UsuarioID = venda.UsuarioID;

            _bancoContext.Vendas.Update(vendaDB);
            _bancoContext.SaveChanges();
            return vendaDB;
        }

        public bool Apagar(int id)
        {
            Venda vendaDB = BuscarPorId(id);
            if (vendaDB == null) throw new Exception("Houve um erro ao apagar a venda!");
            _bancoContext.Vendas.Remove(vendaDB);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}
