using CarStock.Data;
using CarStock.Models;

namespace CarStock.Repository
{
    public class ConcessionariaRepository : IConcessionariaRepository
    {
        private readonly BancoContext _bancoContext;

        public ConcessionariaRepository(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }
        public Concessionaria BuscarPorId(int id)
        {
            return _bancoContext.Concessionarias.FirstOrDefault(x => x.ConcessionariaID == id);
        }
        public List<Concessionaria> BuscarTodos()
        {
            return _bancoContext.Concessionarias.ToList();
        }   
        public Concessionaria Adicionar(Concessionaria concessionaria)
        {
            _bancoContext.Concessionarias.Add(concessionaria);
            _bancoContext.SaveChanges();
            return concessionaria;
        }

        public Concessionaria Atualizar(Concessionaria concessionaria)
        {
            Concessionaria concessionariaDB = BuscarPorId(concessionaria.ConcessionariaID);
            if (concessionariaDB == null) throw new Exception("Houve um erro na atualização da concessionaria!");
            concessionariaDB.Nome = concessionaria.Nome;
            concessionariaDB.Endereco = concessionaria.Endereco;
            concessionariaDB.Cidade = concessionaria.Cidade;
            concessionariaDB.Estado = concessionaria.Estado;
            concessionariaDB.CEP = concessionaria.CEP;
            concessionariaDB.Telefone = concessionaria.Telefone;
            concessionariaDB.Email = concessionaria.Email;
            concessionariaDB.CapacidadeMaximaVeiculos = concessionaria.CapacidadeMaximaVeiculos;
            _bancoContext.Concessionarias.Update(concessionariaDB);
            _bancoContext.SaveChanges();
            return concessionariaDB;
        }

        public bool Apagar(int id)
        {
            Concessionaria concessionariaDB = BuscarPorId(id);
            if (concessionariaDB == null) throw new Exception("Houve um erro ao apagar concessionaria!");
            _bancoContext.Concessionarias.Remove(concessionariaDB);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}