using CarStock.Data;
using CarStock.Models;
using Microsoft.EntityFrameworkCore;

namespace CarStock.Repository
{
    public class VeiculoRepository : IVeiculoRepository
    {
        private readonly BancoContext _bancoContext;

        public VeiculoRepository(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public Veiculo BuscarPorId(int id)
        {
            return _bancoContext.Veiculos.Include(v => v.Fabricante).FirstOrDefault(x => x.VeiculoID == id);
        }
        
        public List<Veiculo> BuscarTodos()
        {
            return _bancoContext.Veiculos.Include(v => v.Fabricante).ToList();
        }   
        
        public Veiculo Adicionar(Veiculo veiculo)
        {
            // O DbSet de Fabricantes é usado para evitar problemas com objetos desconectados
            // do contexto do banco de dados.
            var fabricante = _bancoContext.Fabricantes.FirstOrDefault(f => f.FabricanteID == veiculo.FabricanteID);
            
            if (fabricante == null)
            {
                throw new InvalidOperationException("Fabricante não encontrado.");
            }
            
            // Atribui o objeto fabricante para a propriedade de navegação.
            veiculo.Fabricante = fabricante;

            _bancoContext.Veiculos.Add(veiculo);
            _bancoContext.SaveChanges();
            
            return veiculo;
        }

        public Veiculo Atualizar(Veiculo veiculo)
        {
            Veiculo veiculoDB = BuscarPorId(veiculo.VeiculoID);
            
            if (veiculoDB == null)
            {
                throw new Exception("Houve um erro na atualização do veiculo!");
            }

            // Garante que o FabricanteID é atualizado corretamente.
            veiculoDB.FabricanteID = veiculo.FabricanteID;
            
            veiculoDB.Modelo = veiculo.Modelo;
            veiculoDB.AnoFabricacao = veiculo.AnoFabricacao;
            veiculoDB.Preco = veiculo.Preco;
            veiculoDB.TipoVeiculo = veiculo.TipoVeiculo;
            veiculoDB.Descricao = veiculo.Descricao;
            
            _bancoContext.Update(veiculoDB);
            _bancoContext.SaveChanges();
            
            return veiculoDB;
        }

        public bool Apagar(int id)
        {
            Veiculo veiculoDB = BuscarPorId(id);
            if (veiculoDB == null) throw new Exception("Houve um erro ao apagar veiculo!");
            
            _bancoContext.Veiculos.Remove(veiculoDB);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}