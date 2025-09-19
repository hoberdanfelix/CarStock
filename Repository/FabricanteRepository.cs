using CarStock.Data;
using CarStock.Models;

namespace CarStock.Repository
{
    public class FabricanteRepository : IFabricanteRepository
    {
        private readonly BancoContext _bancoContext;

        public FabricanteRepository(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }
        public Fabricante BuscarPorId(int id)
        {
            return _bancoContext.Fabricantes.FirstOrDefault(x => x.FabricanteID == id);
        }
        public List<Fabricante> BuscarTodos()
        {
            return _bancoContext.Fabricantes.ToList();
        }   
        public Fabricante Adicionar(Fabricante fabricante)
        {
            _bancoContext.Fabricantes.Add(fabricante);
            _bancoContext.SaveChanges();
            return fabricante;
        }

        public Fabricante Atualizar(Fabricante fabricante)
        {
            Fabricante fabricanteDB = BuscarPorId(fabricante.FabricanteID);
            if (fabricanteDB == null) throw new Exception("Houve um erro na atualização do fabricante!");
            fabricanteDB.Nome = fabricante.Nome;
            fabricanteDB.PaisOrigem = fabricante.PaisOrigem;
            fabricanteDB.AnoFundacao = fabricante.AnoFundacao;
            fabricanteDB.Website = fabricante.Website;
            _bancoContext.Fabricantes.Update(fabricanteDB);
            _bancoContext.SaveChanges();
            return fabricanteDB;
        }

        public bool Apagar(int id)
        {
            Fabricante fabricanteDB = BuscarPorId(id);
            if (fabricanteDB == null) throw new Exception("Houve um erro ao apagar fabricante!");
            _bancoContext.Fabricantes.Remove(fabricanteDB);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}